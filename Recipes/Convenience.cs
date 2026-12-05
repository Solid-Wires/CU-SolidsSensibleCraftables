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
                }, () => ModSettings.AquapplesToGWater);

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
            }, () => ModSettings.OpenStoneFruitWithTool);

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
            }, () => ModSettings.CraftableSutures);

            // I would rather edit glowshrooms to drop glowfruit sometimes but I cannot figure out how to edit
            //  building drops without going to extreme measures
            // So instead, you can duplicate just a little bit of biochem fluid using fungus chunks. However, the
            //  recipe requires high INT and only nets you 10 mL of biochem and you need a significant amount of
            //  it to make more biochem down here. But there's a lot of fungus on layer 7.
            // A mushroom tree drops a maximum of 14 chunks, so that means you can craft it up to 7 times to get
            //  back a net of 70 biochem fluid. Not too bad and at least you don't need a campfire.
            RecipeRegistry.Register(new Recipe
            {
                INT = 14,
                category = Recipes.RecipeCategory.Materials,
                result = new RecipeResult { id = "biochem", isLiquid = true, resultCondition = 50.0f },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "funguschunk" },
                    new RecipeItem(0.0f) { specificId = "funguschunk" },
                    new RecipeItem(0.0f) { specificId = "biochem", isLiquid = true, minimumCondition = 40.0f }
                }
            }, () => ModSettings.FungusChunksToBiochem);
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