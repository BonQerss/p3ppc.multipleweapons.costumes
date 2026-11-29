using System.Buffers.Binary;
using System.Text;

namespace p3ppc.multipleweapons.costumes
{
    internal sealed class GmoChunk
    {
        public ushort Type;
        public byte[]? Head;
        public List<GmoChunk>? Children;
        public byte[]? Data;

        public IEnumerable<GmoChunk> Find(ushort type) => Children?.Where(c => c.Type == type) ?? Enumerable.Empty<GmoChunk>();

        public GmoChunk Clone() => new()
        {
            Type = Type,
            Head = Head?.ToArray(),
            Data = Data?.ToArray(),
            Children = Children?.Select(c => c.Clone()).ToList(),
        };
    }

    internal sealed class GmoFile
    {
        public const ushort Model = 0x0003;
        public const ushort Bone = 0x0004;
        public const ushort Material = 0x0008;
        public const ushort Motion = 0x000B;
        public const ushort FCurve = 0x000C;
        public const ushort Animate = 0x80B3;
        public const ushort Helper = 0x80F1;
        private const ushort Arrays = 0x0007;
        private const ushort Tail = 0xFFFF;

        private readonly byte[] _header;
        public readonly List<GmoChunk> Chunks;

        private GmoFile(byte[] header, List<GmoChunk> chunks)
        {
            _header = header;
            Chunks = chunks;
        }

        public static GmoFile Load(byte[] data)
        {
            if (data.Length < 0x10 || data[0] != 'O' || data[1] != 'M' || data[2] != 'G')
                throw new InvalidDataException("Not a GMO file.");
            return new GmoFile(data[..0x10], Parse(data, 0x10, data.Length));
        }

        private static List<GmoChunk> Parse(byte[] d, int offset, int end)
        {
            var list = new List<GmoChunk>();
            while (offset + 8 <= end)
            {
                ushort type = BinaryPrimitives.ReadUInt16LittleEndian(d.AsSpan(offset));
                ushort headSize = BinaryPrimitives.ReadUInt16LittleEndian(d.AsSpan(offset + 2));
                int size = BinaryPrimitives.ReadInt32LittleEndian(d.AsSpan(offset + 4));
                if (size < 8 || offset + size > end)
                    break;

                if ((type & 0x8000) != 0 || type == Arrays || type == FCurve)
                {
                    list.Add(new GmoChunk { Type = type, Data = d[offset..(offset + size)] });
                }
                else
                {
                    int head = Math.Max((int)headSize, 8);
                    list.Add(new GmoChunk { Type = type, Head = d[offset..(offset + head)], Children = Parse(d, offset + head, offset + size) });
                }
                offset += size;
            }

            if (offset < end)
                list.Add(new GmoChunk { Type = Tail, Data = d[offset..end] });
            return list;
        }

        public byte[] Save()
        {
            using var stream = new MemoryStream();
            stream.Write(_header);
            foreach (var chunk in Chunks)
                Write(stream, chunk);
            return stream.ToArray();
        }

        private static void Write(MemoryStream stream, GmoChunk chunk)
        {
            if (chunk.Children == null)
            {
                stream.Write(chunk.Data);
                return;
            }

            long start = stream.Position;
            stream.Write(chunk.Head);
            foreach (var child in chunk.Children)
                Write(stream, child);

            long end = stream.Position;
            stream.Position = start + 4;
            Span<byte> size = stackalloc byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(size, (int)(end - start));
            stream.Write(size);
            stream.Position = end;
        }

        public GmoChunk GetModel() => Chunks[0].Find(Model).First();
    }

    // Puts an outfit on an animation set: the set's motions, weapon mounts and weapon bones on the outfit's mesh
    internal static class CostumeMerge
    {
        private const ushort FrameLoop = 0x80B1;
        private const ushort FrameRate = 0x80B2;
        private const ushort BoneParent = 0x8041;

        private static string BoneName(GmoChunk bone)
        {
            var head = bone.Head!;
            int end = Array.IndexOf(head, (byte)0, 16);
            return Encoding.ASCII.GetString(head, 16, (end < 0 ? head.Length : end) - 16);
        }

        // Bone references are (4 << 16) | 0x1000 | index at offset 8
        private static void ShiftBoneIndex(byte[] data, int from, int shift)
        {
            uint block = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(8));
            int index = (int)(block & 0xFFF);
            if (shift == 0 || block >> 16 != GmoFile.Bone || index < from)
                return;
            BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(8), (block & ~0xFFFu) | (uint)(index + shift));
        }

        public static byte[] Merge(byte[] outfit, byte[] animationSet)
        {
            var target = GmoFile.Load(outfit);
            var source = GmoFile.Load(animationSet);
            var targetModel = target.GetModel();
            var sourceModel = source.GetModel();

            var targetBones = targetModel.Find(GmoFile.Bone).ToList();
            var sourceBones = sourceModel.Find(GmoFile.Bone).ToList();

            // Both start with the vanilla skeleton. Outfit-only bones (finger rigs) stay where they are,
            // the set's weapon bones go after them
            int shared = 0;
            while (shared < targetBones.Count && shared < sourceBones.Count && BoneName(targetBones[shared]) == BoneName(sourceBones[shared]))
                shared++;
            int shift = targetBones.Count - shared;

            for (int i = 0; i < shared; i++)
            {
                var kept = targetBones[i].Children!.Where(c => c.Type != GmoFile.Helper);
                var helpers = sourceBones[i].Children!.Where(c => c.Type == GmoFile.Helper).Select(c => c.Clone());
                targetBones[i].Children = kept.Concat(helpers).ToList();
            }

            var children = targetModel.Children!;
            int insertAt = children.IndexOf(targetBones[^1]) + 1;
            var weaponBones = sourceBones.Skip(shared).Select(b => b.Clone()).ToList();
            foreach (var bone in weaponBones)
                foreach (var parent in bone.Children!.Where(c => c.Type == BoneParent))
                    ShiftBoneIndex(parent.Data!, shared, shift);
            children.InsertRange(insertAt, weaponBones);

            var ownMotions = targetModel.Find(GmoFile.Motion).ToList();
            var materials = MaterialTracks(ownMotions);
            children.RemoveAll(c => c.Type == GmoFile.Motion);

            int index = 0;
            foreach (var motion in sourceModel.Find(GmoFile.Motion))
            {
                var merged = RemapMaterials(motion.Clone(), materials);
                foreach (var animate in merged.Find(GmoFile.Animate))
                    ShiftBoneIndex(animate.Data!, shared, shift);
                if (index < ownMotions.Count)
                    FillMissingTracks(merged, ownMotions[index], shared, targetBones.Count);
                children.Add(merged);
                index++;
            }

            return target.Save();
        }

        private record struct Track(int Material, int Command, string Curve, GmoChunk Animate, GmoChunk FCurve);

        // Material tracks keep the vanilla material name on their curve, so the name says which outfit materials take them
        private static Dictionary<(string Curve, int Command), List<int>> MaterialTracks(IEnumerable<GmoChunk> motions)
        {
            var map = new Dictionary<(string, int), List<int>>();
            foreach (var motion in motions)
            {
                foreach (var t in Tracks(motion))
                {
                    if (!map.TryGetValue((t.Curve, t.Command), out var list))
                        map[(t.Curve, t.Command)] = list = new List<int>();
                    if (!list.Contains(t.Material))
                        list.Add(t.Material);
                }
            }
            return map;
        }

        private static IEnumerable<Track> Tracks(GmoChunk motion)
        {
            var curves = motion.Find(GmoFile.FCurve).ToList();
            foreach (var child in motion.Children!)
            {
                if (child.Type != GmoFile.Animate || child.Data == null || child.Data.Length < 24)
                    continue;

                uint block = BinaryPrimitives.ReadUInt32LittleEndian(child.Data.AsSpan(8));
                int curve = BinaryPrimitives.ReadUInt16LittleEndian(child.Data.AsSpan(20));
                if (block >> 16 != GmoFile.Material || curve >= curves.Count)
                    continue;

                int command = BinaryPrimitives.ReadInt32LittleEndian(child.Data.AsSpan(12));
                yield return new Track((int)(block & 0xFFF), command, CurveName(curves[curve].Data!), child, curves[curve]);
            }
        }

        private static IEnumerable<Track> BoneTracks(GmoChunk motion)
        {
            var curves = motion.Find(GmoFile.FCurve).ToList();
            foreach (var child in motion.Find(GmoFile.Animate))
            {
                if (child.Data == null || child.Data.Length < 24)
                    continue;
                uint block = BinaryPrimitives.ReadUInt32LittleEndian(child.Data.AsSpan(8));
                int curve = BinaryPrimitives.ReadUInt16LittleEndian(child.Data.AsSpan(20));
                if (block >> 16 != GmoFile.Bone || curve >= curves.Count)
                    continue;
                yield return new Track((int)(block & 0xFFF), BinaryPrimitives.ReadInt32LittleEndian(child.Data.AsSpan(12)), "", child, curves[curve]);
            }
        }

        private static string CurveName(byte[] chunk)
        {
            int headSize = BinaryPrimitives.ReadUInt16LittleEndian(chunk.AsSpan(2));
            if (headSize <= 16 || headSize > chunk.Length)
                return "";
            var name = chunk.AsSpan(16, headSize - 16);
            int end = name.IndexOf((byte)0);
            return Encoding.ASCII.GetString(end < 0 ? name : name[..end]);
        }

        private static GmoChunk RemapMaterials(GmoChunk motion, Dictionary<(string Curve, int Command), List<int>> materials)
        {
            var tracks = Tracks(motion).ToDictionary(t => t.Animate);
            var result = new List<GmoChunk>();
            foreach (var child in motion.Children!)
            {
                if (!tracks.TryGetValue(child, out var track))
                {
                    result.Add(child);
                    continue;
                }

                if (!materials.TryGetValue((track.Curve, track.Command), out var targets))
                    continue;

                foreach (int material in targets)
                    result.Add(WithMaterial(child, material));
            }

            motion.Children = result;
            return motion;
        }

        // Bow attack motions are empty in the sets, the outfit's own tracks keep the Evoker hidden there.
        // Bones only the outfit has (finger rigs) keep the outfit's own tracks too.
        private static void FillMissingTracks(GmoChunk motion, GmoChunk own, int firstOwnBone, int ownBoneCount)
        {
            var children = motion.Children!;
            var have = Tracks(motion).Select(t => (t.Material, t.Command)).ToHashSet();
            var ownTracks = Tracks(own).Where(t => have.Add((t.Material, t.Command)))
                .Concat(BoneTracks(own).Where(t => t.Material >= firstOwnBone && t.Material < ownBoneCount));
            foreach (var t in ownTracks.ToList())
            {
                var animate = t.Animate.Clone();
                BinaryPrimitives.WriteUInt16LittleEndian(animate.Data.AsSpan(20), (ushort)children.Count(c => c.Type == GmoFile.FCurve));
                children.Insert(children.FindLastIndex(c => c.Type == GmoFile.Animate || c.Type == FrameLoop || c.Type == FrameRate) + 1, animate);
                int lastCurve = children.FindLastIndex(c => c.Type == GmoFile.FCurve);
                children.Insert(lastCurve < 0 ? children.Count : lastCurve + 1, t.FCurve.Clone());
            }
        }

        private static GmoChunk WithMaterial(GmoChunk animate, int material)
        {
            var copy = animate.Clone();
            BinaryPrimitives.WriteUInt32LittleEndian(copy.Data.AsSpan(8), ((uint)GmoFile.Material << 16) | 0x1000u | (uint)material);
            return copy;
        }
    }
}
