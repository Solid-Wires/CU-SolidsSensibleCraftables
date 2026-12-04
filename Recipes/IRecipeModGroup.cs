
namespace SolidsSensibleCraftables
{
    // Interface for easily outlining what my recipe groups can do
    public interface IRecipeModGroup
    {
        virtual string GetGroupName() => "Undefined";

        void RegisterNewCombinations();

        void RegisterNewProperties();

        virtual void LogFinished() => Plugin.Logger.LogInfo($"All {GetGroupName()} recipes finished registering.");
    }
}