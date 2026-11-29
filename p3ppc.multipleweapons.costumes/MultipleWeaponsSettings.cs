using System.Text.Json;

namespace p3ppc.multipleweapons.costumes
{
    // The animation set Multiple Weapons uses for each weapon, read from its own Config.json
    internal sealed class MultipleWeaponsSettings
    {
        public const string ModId = "P3PPC.MultipleWeapons";

        // Pack number in the bcXXX_wpN file names, the ModelSets folder and the source names in order of the Multiple Weapons enums
        public static readonly (int Pack, string Name, string[] Sources)[] Weapons =
        {
            (0, "OneHandedSword", new[] { "P3PProtagonist", "FESProtagonist", "Mitsuru" }),
            (1, "TwoHandedSword", new[] { "FESProtagonist", "Junpei", "YuP4G" }),
            (2, "Axe", new[] { "FESProtagonist", "Shinjiro", "Metis" }),
            (3, "Bow", new[] { "FESProtagonist", "Yukari" }),
            (4, "Spear", new[] { "FESProtagonist", "Kotone", "Ken" }),
            (5, "Fists", new[] { "FESProtagonist", "Akihiko" }),
        };

        // Multiple Weapons defaults when its config has no value yet
        private static readonly Dictionary<string, string> Defaults = new()
        {
            ["OneHandedSwordMakotoAnimations"] = "FESProtagonist", ["OneHandedSwordKotoneAnimations"] = "Mitsuru",
            ["TwoHandedSwordMakotoAnimations"] = "FESProtagonist", ["TwoHandedSwordKotoneAnimations"] = "YuP4G",
            ["AxeMakotoAnimations"] = "FESProtagonist", ["AxeKotoneAnimations"] = "Metis",
            ["BowMakotoAnimations"] = "FESProtagonist", ["BowKotoneAnimations"] = "Yukari",
            ["SpearMakotoAnimations"] = "FESProtagonist", ["SpearKotoneAnimations"] = "Ken",
            ["FistsMakotoAnimations"] = "FESProtagonist", ["FistsKotoneAnimations"] = "Akihiko",
        };

        private readonly Dictionary<string, string> _values = new(StringComparer.OrdinalIgnoreCase);

        public static MultipleWeaponsSettings Load(string configDirectory, Action<string> log)
        {
            var settings = new MultipleWeaponsSettings();
            string path = Path.Combine(configDirectory, "Config.json");
            if (!File.Exists(path))
            {
                log("Multiple Weapons has no saved config yet, using its default animation sets.");
                return settings;
            }

            try
            {
                using var document = JsonDocument.Parse(File.ReadAllBytes(path));
                foreach (var property in document.RootElement.EnumerateObject())
                {
                    if (property.Value.ValueKind == JsonValueKind.String)
                        settings._values[property.Name] = property.Value.GetString()!;
                    else if (property.Value.ValueKind == JsonValueKind.Number)
                        settings._values[property.Name] = property.Value.GetRawText();
                }
            }
            catch (Exception e)
            {
                log($"Couldn't read the Multiple Weapons config ({e.Message}), using its default animation sets.");
            }
            return settings;
        }

        public string GetSource(string weapon, string protagonist, string[] sources)
        {
            string key = $"{weapon}{protagonist}Animations";
            string value = _values.TryGetValue(key, out var v) ? v : Defaults[key];
            // Older configs can store the enum number
            if (int.TryParse(value, out int index) && index >= 0 && index < sources.Length)
                return sources[index];
            return sources.FirstOrDefault(s => s.Equals(value, StringComparison.OrdinalIgnoreCase)) ?? Defaults[key];
        }
    }
}
