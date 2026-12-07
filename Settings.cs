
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
        public static bool CraftableFannyPack;
        public static bool CraftableTrashBag;
        public static bool CraftableLighter;
        public static bool CraftableClawPack;
        public static bool CraftableClimbingClaws;

        // Opinionated
        public static bool CraftableLegPouch;
        public static bool CraftableSmallBackpack;
        public static bool CraftableBandolier;

        public ModSettings()
        {
            const string SettingsGUID = "solidssensiblecraftables.settings";
            var tab = ModOptionCategory.Localized($"{SettingsGUID}.category");
            
            // Conveniences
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
            
            // Progress Gaps
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablefannypack", true)
                .WithCategory(tab)
                .OnApply(value => CraftableFannyPack = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftabletrashbag", true)
                .WithCategory(tab)
                .OnApply(value => CraftableTrashBag = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablelighter", true)
                .WithCategory(tab)
                .OnApply(value => CraftableLighter = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftableclawpack", true)
                .WithCategory(tab)
                .OnApply(value => CraftableClawPack = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftableclimbingclaws", true)
                .WithCategory(tab)
                .OnApply(value => CraftableClimbingClaws = value));

            // Opinionated
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablelegpouch", true)
                .WithCategory(tab)
                .OnApply(value => CraftableLegPouch = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablesmallbackpack", true)
                .WithCategory(tab)
                .OnApply(value => CraftableSmallBackpack = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablebandolier", true)
                .WithCategory(tab)
                .OnApply(value => CraftableBandolier = value));
        }
    }
}