using System.Drawing;
using CriFs.V2.Hook.Interfaces;
using p3ppc.multipleweapons.costumes.Configuration;
using p3ppc.multipleweapons.costumes.Template;
using Reloaded.Mod.Interfaces;

namespace p3ppc.multipleweapons.costumes
{
    public class Mod : ModBase
    {
        private readonly ILogger _logger = null!;
        private Config _configuration = null!;

        public Mod(ModContext context)
        {
            _logger = context.Logger;
            _configuration = context.Configuration;
            var loader = context.ModLoader;

            string weaponsDirectory = loader.GetDirectoryForModId(MultipleWeaponsSettings.ModId);
            if (string.IsNullOrEmpty(weaponsDirectory) || !Directory.Exists(Path.Combine(weaponsDirectory, "ModelSets")))
            {
                Log("Multiple Weapons isn't installed.", Color.Red);
                return;
            }

            var controller = loader.GetController<ICriFsRedirectorApi>();
            if (controller == null || !controller.TryGetTarget(out var criFs) || criFs == null)
            {
                Log("CRI FS Hook isn't available.", Color.Red);
                return;
            }

            string modDirectory = loader.GetDirectoryForModId(context.ModConfig.ModId);
            var settings = MultipleWeaponsSettings.Load(loader.GetModConfigDirectory(MultipleWeaponsSettings.ModId), m => Log(m, Color.Yellow));
            var packs = new CostumePacks(modDirectory, weaponsDirectory, m => Log(m, Color.Yellow));

            try
            {
                var c = _configuration;
                Build(packs, "Makoto", "bc001", typeof(Config.MakotoOutfit), new (string, Enum)[]
                {
                    ("", c.Makoto_bc001), ("_c0", c.Makoto_bc001_c0), ("_c1", c.Makoto_bc001_c1), ("_c2", c.Makoto_bc001_c2),
                    ("_c5", c.Makoto_bc001_c5), ("_c9", c.Makoto_bc001_c9), ("_nx", c.Makoto_bc001_nx),
                }, settings);
                Build(packs, "Kotone", "bc063", typeof(Config.KotoneOutfit), new (string, Enum)[]
                {
                    ("", c.Kotone_bc063), ("_c0", c.Kotone_bc063_c0), ("_c1", c.Kotone_bc063_c1), ("_c2", c.Kotone_bc063_c2),
                    ("_c3", c.Kotone_bc063_c3), ("_c5", c.Kotone_bc063_c5), ("_c9", c.Kotone_bc063_c9), ("_nx", c.Kotone_bc063_nx),
                }, settings);
                int count = packs.Finish();
                if (count > 0)
                    criFs.AddProbingPath(CostumePacks.ProbingPath);
                Log($"{count} costume packs ready.", Color.Green);
            }
            catch (Exception e)
            {
                Log($"Costume packs failed: {e.Message}", Color.Red);
            }
        }

        private void Build(CostumePacks packs, string protagonist, string model, Type outfits, IEnumerable<(string Slot, Enum Outfit)> slots, MultipleWeaponsSettings settings)
        {
            foreach (var (slot, chosen) in slots)
            {
                var outfit = chosen;
                if (outfit.ToString() == "Random")
                {
                    outfit = packs.PickRandom(outfits, model, slot);
                    Log($"{model}{slot}: {CostumePacks.NameOf(outfit)}", Color.LightBlue);
                }
                if (outfit.ToString() == "Vanilla")
                    continue;

                string? path = packs.FindOutfit(outfit, model, slot);
                if (path == null)
                {
                    Log($"{CostumePacks.NameOf(outfit)} has no model for {model}{slot}, using vanilla.", Color.Yellow);
                    continue;
                }
                packs.Build(protagonist, model, slot, path, settings);
            }
        }

        public override void ConfigurationUpdated(Config configuration)
        {
            _configuration = configuration;
            Log("Outfit changes apply the next time the game starts.", Color.Yellow);
        }

        private void Log(string message, Color color) => _logger.WriteLine($"[MW Costumes] {message}", color);

#pragma warning disable CS8618
        public Mod() { }
#pragma warning restore CS8618
    }
}
