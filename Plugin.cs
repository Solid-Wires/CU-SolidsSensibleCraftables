using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;

namespace SolidsSensibleCraftables;

[BepInPlugin(ModGUID, ModName, ModVersion)]
[BepInDependency("net.cucorelib", BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BaseUnityPlugin
{
    public const string ModGUID = "com.solidwires.sensiblecraftables";
    public const string ModName = "Solid's Sensible Craftables";
    public const string ModVersion = "0.6.0";
    public const bool LogVerbose = false;

    internal static new ManualLogSource Logger;
    public static Plugin Instance { get; private set; }

    public static Dictionary<string, bool> EnabledFeatures;
        
    private void Awake()
    {
        Logger = base.Logger;
        Instance = this;
        new ModSettings();
        
        // Register all recipes
        new ConvenienceRecipes();
        new ProgressGapRecipes();
        new OpinionatedRecipes();

        Logger.LogInfo("Loaded!");
    }

    
}
