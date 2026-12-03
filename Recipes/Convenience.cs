using System.Collections.Generic;
using BepInEx.Logging;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;

namespace SolidsSensibleCraftables
{
    
    // Recipes specifically for issues related to consistencies for missing interactability with the environment
    public sealed class ConvenienceRecipes : IRecipeModGroup
    {
        public ConvenienceRecipes()
        {
            RegisterNewCombinations();
            RegisterNewProperties();
            ((IRecipeModGroup)this).LogFinished();
        }

        public string GetGroupName() => "Convenience";

        public void RegisterNewCombinations()
        {
            // Groundwater from aquapples using a cutting tool
            //  The conversion isn't perfect so you lose a little bit of water mass but you get
            //  a perfect ratio of 4 aquapples = 300 mL groundwater
            RecipeRegistry.Register(new Recipe
            {
                INT = 1,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult { id = "groundwater", isLiquid = true, resultCondition = 75.0f },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.5f) { specificId = "aquapple" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting", 0.5f), destroyItem = false }
                }
            });

            // Opened stone fruit using a hammering tool instead of your mouth
            RecipeRegistry.Register(new Recipe
            {
                INT = 1,
                category = Recipes.RecipeCategory.Food,
                result = new RecipeResult { id = "stonefruitopen" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "stonefruitclosed" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("hammering", 0.5f), destroyItem = false }
                }
            });

            // Craftable medical sutures in a similar way to tweezers but requires string
            //  Just like tweezers the craft isn't perfect and it only crafts into 50% condition
            //  But unlike tweezers you can combine sutures to increase their condition
            RecipeRegistry.Register(new Recipe
            {
                INT = 11,
                category = Recipes.RecipeCategory.Medicine,
                result = new RecipeResult { id = "medicalsuture", resultCondition = 0.5f },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("hammering"), destroyItem = false },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false }
                }
            });
        }

        public void RegisterNewProperties()
        {
            // Dry foliage now has flammable quality
            CUCoreUtils.EditVanillaItem("dryfoliage", info =>
            {
                info.qualities.Add(new CraftingQuality("flammable"));
            });
        }
    }
}