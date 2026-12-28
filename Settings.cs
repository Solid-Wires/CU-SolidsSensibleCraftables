
using CUCoreLib.Data;
using CUCoreLib.Registries;

namespace SolidsSensibleCraftables
{
    public class ModSettings
    {
        // Conveniences
        public static bool AquapplesToGWater;
        public static bool CraftableSutures;
        public static bool CraftableAdhesiveBandages;
        public static bool FungusChunksToBiochem;

        // Progress Gaps
        public static bool CraftableFannyPack;
        public static bool CraftableLiquidPouch;
        public static bool CraftableTrashBag;
        public static bool CraftableLighter;
        public static bool CraftableClawPack;
        public static bool CraftableClimbingClaws;
        public static bool CraftableRippedBag;

        // Opinionated
        public static bool CraftableLegPouch;
        public static bool CraftableSmallBackpack;
        public static bool CraftableBandolier;
        public static bool CraftableMedkit;
        public static bool CraftableMP3Player;

        public ModSettings()
        {
            const string SettingsGUID = "solidssensiblecraftables.settings";
            var tab = ModOptionCategory.Localized($"{SettingsGUID}.category");
            
            // Conveniences
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.aquappletogwater", true)
                .WithCategory(tab)
                .OnApply(value => AquapplesToGWater = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablesutures", true)
                .WithCategory(tab)
                .OnApply(value => CraftableSutures = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftableadhesivebandages", true)
                .WithCategory(tab)
                .OnApply(value => CraftableAdhesiveBandages = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.funguschunktobiochem", true)
                .WithCategory(tab)
                .OnApply(value => FungusChunksToBiochem = value));
            
            // Progress Gaps
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablefannypack", true)
                .WithCategory(tab)
                .OnApply(value => CraftableFannyPack = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftableliquidpouch", true)
                .WithCategory(tab)
                .OnApply(value => CraftableLiquidPouch = value));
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
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablerippedbag", true)
                .WithCategory(tab)
                .OnApply(value => CraftableRippedBag = value));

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
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablemedkit", true)
                .WithCategory(tab)
                .OnApply(value => CraftableMedkit = value));
            ModOptionsRegistry.Register(ModOptionDefinition.Bool($"{SettingsGUID}.craftablemp3player", true)
                .WithCategory(tab)
                .OnApply(value => CraftableMP3Player = value));
        }
    }
}