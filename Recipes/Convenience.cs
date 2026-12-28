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
                    category = Recipes.RecipeCategory.Materials,
                    result = new RecipeResult { id = "groundwater", isLiquid = true, resultCondition = 75.0f },
                    items = new List<RecipeItem>
                    {
                        new RecipeItem(0.5f) { specificId = "aquapple" },
                        new RecipeItem(0.0f) { quality = new CraftingQuality("cutting", 1.0f), destroyItem = false }
                    }
                }, () => ModSettings.AquapplesToGWater);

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

            // Ability to craft adhesive bandages
            // I mean it's way better than a ripped dressing if you intend to use all 7 uses. It DOES stack.
            // AND it's COMBINABLE with other adhesive bandages!!!
            //  Which would be -0.63L/m bleeding, +21 skin health - this is applied through a VERY short duration.
            // Okay, so if I cut the durability in a quarter so that it's more obnoxious to craft then it will
            //  instead turn out to be -0.18L/m bleeding, +6 skin health on 2 uses
            // So now only slightly better than a ripped dressing if used on a single limb. But remember - it doesn't
            //  heal fractures. Though it's a bit too powerful on restoring skin health still.
            // Biochem is adhesive. So.. I guess we could use that? 5 mL per use. May have something to do with
            //  affecting the durability of the craft for your lore explanation of its inefficiency.
            // Also requires at least 5 opiate quality since it reduces pain and sure, maybe its involved in skin health.
            // 7 INT is when you start discovering opium, so I think it's fine where it is but idk.
            RecipeRegistry.Register(new Recipe
            {
                INT = 6,
                category = Recipes.RecipeCategory.Medicine,
                result = new RecipeResult { id = "adhesivebandage", resultCondition = 0.25f },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specificId = "rippeddressing" },
                    new RecipeItem(10.0f) { specificId = "biochem", isLiquid = true },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("opiate", 5.0f), isLiquid = true },
                }
            }, () => ModSettings.CraftableAdhesiveBandages);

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
                    new RecipeItem(40.0f) { specificId = "biochem", isLiquid = true }
                }
            }, () => ModSettings.FungusChunksToBiochem);
        }
    }
}