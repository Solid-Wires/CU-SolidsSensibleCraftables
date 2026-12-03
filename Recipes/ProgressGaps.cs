using System.Collections.Generic;
using CUCoreLib.Registries;

namespace SolidsSensibleCraftables
{
    // Recipes that could be argued that they are missing which could improve the game's progression from their additions
    public sealed class ProgressGapRecipes : IRecipeModGroup
    {

        public ProgressGapRecipes()
        {
            RegisterNewCombinations();
            ((IRecipeModGroup)this).LogFinished();
        }

        public string GetGroupName() => "Progression Gap";

        public void RegisterNewCombinations()
        {
            // Ability to create a fanny pack. Because it is conceptually very simple and ingenius - a pouch on your
            //  abdomen for various medical supplies and the like, similar to your belt. 
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "fannypack" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "rope" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { specificId = "biochem", isLiquid = true, minimumCondition = 10.0f },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                }
            });

            // Ability to melt plastic and create a trash bag in case you still don't have any good auxiliary storage
            //  That way, you aren't stuck with foliage bags and at the mercy of bad RNG
            RecipeRegistry.Register(new Recipe
            {
                INT = 11,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "trashbag" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { quality = new CraftingQuality("heatsource"), destroyItem = false },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { specificId = "biochem", isLiquid = true, minimumCondition = 30.0f },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                }
            });

            // Ability to create an okay lighter instead of relying on the abhorrent firestarter
            //  Loosely based off of SillyLKH's recipe but with my own tweaks
            // For balancing reasons, the lighter you craft isn't perfect since crude oil burns poorly
            //  compared to actual lighter fluid (naptha) so it only lasts for 30 campfires.
            //  Real lighters apparently only use 5-10 mL of naptha which would then yield 100% condition of the lighter
            // You're going to have to keep some oil on you if you want the lighter in later levels (rewarding foresight)
            RecipeRegistry.Register(new Recipe
            {
                INT = 14,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "lighter", resultCondition = 0.3f },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "oil", isLiquid = true, minimumCondition = 30.0f },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "scraptube" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { specificId = "biochem", isLiquid = true, minimumCondition = 10.0f },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("hammering"), destroyItem = false }
                }
            });
        }

        public void RegisterNewProperties()
        {
            throw new System.NotImplementedException();
        }
    }
}