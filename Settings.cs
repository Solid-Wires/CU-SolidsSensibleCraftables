
using CUCoreLib.Data;
using CUCoreLib.Registries;

namespace SolidsSensibleCraftables
{
    public class ModSettings
    {
        // Conveniences
        public static bool AquapplesToGWater;
        public static bool OpenStoneFruitWithTool;
        public static bool CraftableSutures;
        public static bool FungusChunksToBiochem;

        // Progress Gaps


        // Opinionated


        public ModSettings()
        {
            const string SettingsGUID = "solidssensiblecraftables.settings";
            var tab = ModOptionCategory.Localized($"{SettingsGUID}.category");
            
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.aquappletogwater", true)
                .WithCategory(tab)
                .OnApply(value => AquapplesToGWater = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.stonefruitwithtool", true)
                .WithCategory(tab)
                .OnApply(value => OpenStoneFruitWithTool = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablesutures", true)
                .WithCategory(tab)
                .OnApply(value => CraftableSutures = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.funguschunktobiochem", true)
                .WithCategory(tab)
                .OnApply(value => FungusChunksToBiochem = value));
        }
    }
}