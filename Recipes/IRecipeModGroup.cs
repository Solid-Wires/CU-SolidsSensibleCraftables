
namespace SolidsSensibleCraftables
{
    public interface IRecipeModGroup
    {
        virtual string GetGroupName() => "Undefined";

        void RegisterNewCombinations();

        void RegisterNewProperties();

        virtual void LogFinished() => Plugin.Logger.LogInfo($"All {GetGroupName()} recipes finished registering.");
    }
}