using System.Collections.Generic;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;

namespace SolidsSensibleCraftables
{
    // Recipes which the dev would likely disagree with and I can't really make them work very well but I wanted to
    //  add these in anyways because I still wish these recipes could be here in some way
    public sealed class OpinionatedRecipes : IRecipeModGroup
    {
        public OpinionatedRecipes()
        {
            RegisterNewCombinations();
            ((IRecipeModGroup)this).LogFinished();
        }

        public string GetGroupName() => "Opinionated";

        public void RegisterNewCombinations()
        {
            // Ability to create the leg pouch.
            //  Can be crafted alongside the same time frame as material pouch
            //  Is actually made of leather but materials make it arguably close enough to the real thing
            RecipeRegistry.Register(new Recipe
            {
                INT = 10,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "legpouch" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "rope" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "woodpanel" },
                    new RecipeItem(0.0f) { specificId = "woodpanel" },
                    new RecipeItem(0.0f) { specificId = "canvas" },
                    new RecipeItem(0.0f) { specificId = "canvas" },
                    new RecipeItem(0.0f) { specificId = "canvas" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                }
            });

            // Ability to create the small backpack.
            //  I know the large backpack exists but I like playing as SAW-03s and they struggle with encumberance
            //  so it's more of a sidegrade to me rather than a downgrade (longetivity vs capacity)
            //  Out of my own preference I just like this better because it lasts longer
            //  Is actually made of leather but materials make it arguably close enough to the real thing
            RecipeRegistry.Register(new Recipe
            {
                INT = 13,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "smallpack" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "rope" },
                    new RecipeItem(0.0f) { specificId = "woodpanel" },
                    new RecipeItem(0.0f) { specificId = "woodpanel" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("nails"), destroyItem = false },
                    new RecipeItem(0.0f) { specificId = "canvas" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("hammering"), destroyItem = false },
                }
            });

            // Ability to create the bandolier.
            //  By the time you discover round manufacturing you should at least think about where you're
            //  going to put all of that ammo besides inconveniently in your material pouch!
            //  Is probably made of leather but materials make it arguably close enough to the real thing
            RecipeRegistry.Register(new Recipe
            {
                INT = 12,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "bandolier" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "rope" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "woodpanel" },
                    new RecipeItem(0.0f) { specificId = "woodpanel" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                }
            });

            // Recipe for makeshift headlamp will only require foliage instead of a stiff carcass
            //  since it doesn't offer any protection. Buffed int requirement to 1. However, you now
            //  obviously need at least 90% condition fruit to even consider making this.
            // Unfortunately as of now the latest nightly available is causing errors on reading the recipe so
            //  this only lowers the INT requirement to 1 for now.
            CUCoreUtils.EditRecipe("makeshiftheadlamp", recipe =>
            {
                recipe.INT = 1;
                // recipe.items = new List<RecipeItem>
                // {
                //     new RecipeItem(0.0f) { quality = new CraftingQuality("foliage") },
                //     new RecipeItem(0.9f) { specificId = "glowplantfruit" },
                //     new RecipeItem(0.0f) { specificId = "rope" },
                // };
            });
        }

        public void RegisterNewProperties()
        {
            throw new System.NotImplementedException();
        }
    }
}