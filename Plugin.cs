using BepInEx;
using BepInEx.Logging;

namespace SolidsSensibleCraftables;

[BepInPlugin(ModGUID, ModName, ModVersion)]
[BepInDependency("net.cucorelib", BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BaseUnityPlugin
{
    public const string ModGUID = "com.solidwires.sensiblecraftables";
    public const string ModName = "Solid's Sensible Craftables";
    public const string ModVersion = "0.4.0";

    internal static new ManualLogSource Logger;
    public static Plugin Instance { get; private set; }
        
    private void Awake()
    {
        Logger = base.Logger;
        Instance = this;
        
        // Register all recipes
        ConvenienceRecipes.Register();
        ProgressGapRecipes.Register();
        OpinionatedRecipes.Register();

        Logger.LogInfo("Loaded!");
    }
}
