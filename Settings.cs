
using CUCoreLib.Data;
using CUCoreLib.Registries;

namespace SolidsSensibleCraftables
{
    public class ModSettings
    {
        public static bool AquapplesToGWater;

        public ModSettings()
        {
            const string SettingsGUID = "solidssensiblecraftables.settings";
            var tab = ModOptionCategory.Localized($"{SettingsGUID}.category");
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.aquappletogwater", true)
                .WithCategory(tab)
                .OnApply(value => AquapplesToGWater = value));
        }
    }
}