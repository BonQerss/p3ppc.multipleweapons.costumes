using System.ComponentModel.DataAnnotations;
using System.Reflection;
using p3ppc.multipleweapons.costumes.Configuration;

namespace p3ppc.multipleweapons.costumes
{
    // Writes bcXXX_cN_wpN packs: an outfit merged with each animation set Multiple Weapons uses.
    // Packs are only rebuilt when the outfit or set files change.
    internal sealed class CostumePacks
    {
        private const int Version = 4;
        public const string ProbingPath = "Generated/P5REssentials/CPK";

        private readonly string _modDirectory;
        private readonly string _weaponsDirectory;
        private readonly string _packDirectory;
        private readonly string _builtList;
        private readonly Action<string> _log;
        private readonly Dictionary<string, string> _previous = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _built = new(StringComparer.OrdinalIgnoreCase);
        private readonly Random _random = new();

        public CostumePacks(string modDirectory, string weaponsDirectory, Action<string> log)
        {
            _modDirectory = modDirectory;
            _weaponsDirectory = weaponsDirectory;
            _log = log;
            _packDirectory = Path.Combine(modDirectory, "Generated", "P5REssentials", "CPK", "p3p", "model", "pack");
            _builtList = Path.Combine(modDirectory, "Generated", "built.txt");
            Directory.CreateDirectory(_packDirectory);

            if (File.Exists(_builtList))
            {
                foreach (string line in File.ReadAllLines(_builtList))
                {
                    int tab = line.IndexOf('\t');
                    if (tab > 0)
                        _previous[line[..tab]] = line[(tab + 1)..];
                }
            }
        }

        // Folder under Outfits, it holds bc001.GMO for every costume or bc001_c0.GMO for one
        private static readonly Dictionary<Enum, string> Folders = new()
        {
            [Config.MakotoOutfit.P3FModelPort] = "P3F Model Port/Makoto",
            [Config.MakotoOutfit.PhantomThief] = "Phantom Thieves/Makoto",
            [Config.MakotoOutfit.Nahobino] = "Nahobino/Makoto",
            [Config.MakotoOutfit.Q2] = "Q2/Makoto",
            [Config.MakotoOutfit.JustAPhase] = "Just-A-Phase/Makoto",
            [Config.MakotoOutfit.Messiah] = "Persona Outfits/Makoto/Messiah",
            [Config.MakotoOutfit.Orpheus] = "Persona Outfits/Makoto/Orpheus",
            [Config.MakotoOutfit.OrpheusTelos] = "Persona Outfits/Makoto/Orpheus Telos",
            [Config.MakotoOutfit.P4AU] = "P4AU/Makoto",
            [Config.MakotoOutfit.P3R] = "P3R/Makoto",
            [Config.MakotoOutfit.Yasogami] = "Yasogami High/Makoto",
            [Config.MakotoOutfit.VelvetRoom] = "Velvet Room/Makoto",
            [Config.MakotoOutfit.Butler] = "Butler/Makoto",
            [Config.MakotoOutfit.Summer] = "Summer Uniforms/Makoto",
            [Config.MakotoOutfit.Answer] = "Answer/Makoto",
            [Config.MakotoOutfit.Agent] = "Agent/Makoto",
            [Config.MakotoOutfit.Featherman] = "Featherman/Makoto",
            [Config.MakotoOutfit.Shujin] = "Shujin/Makoto",
            [Config.KotoneOutfit.P3FModelPort] = "P3F Model Port/Kotone",
            [Config.KotoneOutfit.Violet] = "Phantom Thieves/Kotone/Violet",
            [Config.KotoneOutfit.Joker] = "Phantom Thieves/Kotone/Joker",
            [Config.KotoneOutfit.Shujin] = "Shujin/Kotone",
            [Config.KotoneOutfit.Nahobino] = "Nahobino/Kotone",
            [Config.KotoneOutfit.Q2] = "Q2/Kotone",
            [Config.KotoneOutfit.Messiah] = "Persona Outfits/Kotone/Messiah",
            [Config.KotoneOutfit.Orpheus] = "Persona Outfits/Kotone/Orpheus",
            [Config.KotoneOutfit.OrpheusTelos] = "Persona Outfits/Kotone/Orpheus Telos",
            [Config.KotoneOutfit.Yasogami] = "Yasogami High/Kotone",
            [Config.KotoneOutfit.Answer] = "Answer/Kotone",
            [Config.KotoneOutfit.Agent] = "Agent/Kotone",
            [Config.KotoneOutfit.Featherman] = "Featherman/Kotone",
            [Config.KotoneOutfit.VelvetRoom] = "Velvet Room/Kotone",
            [Config.KotoneOutfit.Christmas] = "Christmas Outfits/Kotone",
        };

        public static string NameOf(Enum outfit) =>
            outfit.GetType().GetField(outfit.ToString())?.GetCustomAttribute<DisplayAttribute>()?.Name ?? outfit.ToString();

        public string? FindOutfit(Enum outfit, string model, string slot)
        {
            if (!Folders.TryGetValue(outfit, out var folder))
                return null;

            foreach (string file in new[] { $"{model}{slot}.GMO", $"{model}.GMO" })
            {
                string path = Path.Combine(_modDirectory, "Outfits", folder, file);
                if (File.Exists(path))
                    return path;
            }
            return null;
        }

        public Enum PickRandom(Type outfits, string model, string slot)
        {
            var choices = Enum.GetValues(outfits).Cast<Enum>().Where(o => FindOutfit(o, model, slot) != null).ToList();
            return choices.Count == 0 ? (Enum)Enum.ToObject(outfits, 0) : choices[_random.Next(choices.Count)];
        }

        public void Build(string protagonist, string model, string slot, string outfitPath, MultipleWeaponsSettings settings)
        {
            byte[]? outfit = null;
            foreach (var (pack, weapon, sources) in MultipleWeaponsSettings.Weapons)
            {
                string source = settings.GetSource(weapon, protagonist, sources);
                string setDirectory = Path.Combine(_weaponsDirectory, "ModelSets", weapon, source, protagonist, "P5REssentials", "CPK", "p3p", "model", "pack");
                string basePack = Path.Combine(setDirectory, $"{model}_wp{pack}.pac");
                string slotPack = Path.Combine(setDirectory, $"{model}{slot}_wp{pack}.pac");
                if (!File.Exists(basePack))
                {
                    _log($"{weapon}/{source} has no {model}_wp{pack}.pac, skipped.");
                    continue;
                }

                string name = $"{model}{slot}_wp{pack}";
                string target = Path.Combine(_packDirectory, name + ".pac");
                string stamp = $"{Version}|{Stamp(outfitPath)}|{Stamp(basePack)}|{Stamp(slotPack)}";
                _built[name] = stamp;
                if (File.Exists(target) && _previous.TryGetValue(name, out var old) && old == stamp)
                    continue;

                try
                {
                    outfit ??= File.ReadAllBytes(outfitPath);
                    var baseEntries = Pac.Read(basePack);
                    byte[] set = baseEntries.First(e => IsGmo(e.Name)).Data;
                    byte[] merged = CostumeMerge.Merge(outfit, set);

                    // Voices and costume effects come from the slot's own pack
                    var extras = (File.Exists(slotPack) ? Pac.Read(slotPack) : baseEntries).Where(e => !IsGmo(e.Name));
                    Pac.Write(target, new[] { ($"{name}.GMO", merged) }.Concat(extras));
                }
                catch (Exception e)
                {
                    _built.Remove(name);
                    _log($"Couldn't build {name}: {e.Message}");
                }
            }
        }

        public int Finish()
        {
            foreach (string file in Directory.EnumerateFiles(_packDirectory))
            {
                if (file.EndsWith(".tmp") || !_built.ContainsKey(Path.GetFileNameWithoutExtension(file)))
                    File.Delete(file);
            }
            File.WriteAllLines(_builtList, _built.OrderBy(p => p.Key).Select(p => $"{p.Key}\t{p.Value}"));
            return _built.Count;
        }

        private static bool IsGmo(string name) => name.EndsWith(".GMO", StringComparison.OrdinalIgnoreCase);

        private static string Stamp(string path)
        {
            var info = new FileInfo(path);
            return info.Exists ? $"{path}:{info.Length}:{info.LastWriteTimeUtc.Ticks}" : $"{path}:none";
        }
    }
}
