#pragma warning disable CS0162 // Suppress unreachable code detected

namespace SolidsSensibleCraftables
{
    // Interface for easily outlining what my recipe groups can do
    public interface IRecipeModGroup
    {
        virtual string GetGroupName() => "Undefined";

        void RegisterNewCombinations();

        virtual void LogFinished()
        {
            if (Plugin.LogVerbose)
            {
                Plugin.Logger.LogInfo($"All {GetGroupName()} recipes finished registering.");
            }
        }
    }
}