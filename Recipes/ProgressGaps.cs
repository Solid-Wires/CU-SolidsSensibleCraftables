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
                INT = 11,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "fannypack" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "rope" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(10.0f) { specificId = "biochem", isLiquid = true },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                }
            }, () => ModSettings.CraftableFannyPack);

            // Ability to create the liquid pouch. Because some people like it for some reason, but I can see why. 
            //  I suppose you could say it's an alternative to the fanny pack, should be crafted in a similar way to the belt.
            // Literally identical to creating an IV bag but needs 2 additional plastic (total 8 in contrast to 6)
            //  so that you can store about 1000 mL of any liquid. Also doesn't use an injector.
            RecipeRegistry.Register(new Recipe
            {
                INT = 11,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "liquidpouch" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "rope" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "woodpanel" },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { specificId = "flexiglass" },
                    new RecipeItem(0.0f) { specificId = "flexiglass" },
                    new RecipeItem(0.0f) { specificId = "flexiglass" },
                    new RecipeItem(30.0f) { specificId = "biochem", isLiquid = true },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                }
            }, () => ModSettings.CraftableLiquidPouch);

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
                    new RecipeItem(30.0f) { specificId = "biochem", isLiquid = true },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                }
            }, () => ModSettings.CraftableTrashBag);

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
                    new RecipeItem(30.0f) { specificId = "oil", isLiquid = true },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { specificId = "scraptube" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(10.0f) { specificId = "biochem", isLiquid = true },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("hammering"), destroyItem = false }
                }
            }, () => ModSettings.CraftableLighter);

            // Ability to create the claw pack as an alternative digging tool in contrast to "makeshift digging tool"
            //  Really almost made alongside pickaxe and machete but good to make if you just can't make either at the moment
            // Based on its stats, it sits in between the two with higher durability, but do keep in mind that as an
            //  actual digging tool it loses its durability faster due to less single contact damage in contrast to pickaxe
            //  and it is a far less efficient cutting tool than machete
            RecipeRegistry.Register(new Recipe
            {
                INT = 11,
                category = Recipes.RecipeCategory.Tools,
                result = new RecipeResult { id = "claws" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.9f) { specificId = "scrapcube" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(30.0f) { specificId = "biochem", isLiquid = true },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("nails"), destroyItem = false },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("hammering"), destroyItem = false }
                }
            }, () => ModSettings.CraftableClawPack);

            // Ability to craft the climbing claws using a claw pack and technically making another one in the recipe
            //  You can't just use claws that are about to break! It needs to be at least 1/3rds condition left to be
            //  usable on the offhand. You unlock it alongside claw pack, however...
            // This is quite expensive, but I think it's balanced considering how good it is to have infinite wall jumps
            //  and it intuitively makes sense that you are just using two claw packs and cutting rubber to make them
            //  wearable.
            RecipeRegistry.Register(new Recipe
            {
                INT = 11,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "climbingclaws" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.33f) { specificId = "claws" },
                    new RecipeItem(0.9f) { specificId = "scrapcube" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("nails"), destroyItem = false },
                    new RecipeItem(40.0f) { specificId = "biochem", isLiquid = true },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("hammering"), destroyItem = false }
                }
            }, () => ModSettings.CraftableClimbingClaws);

            // Ability to craft a very ripped bag so that you can craft the duffel bag
            //  So the duffel bag you'll craft ends up actually costing 1 rope, 3 wood panels, 3 string, 2 canvases,
            //  2 cutting quality, 0.5 nails quality, and 0.5 hammering quality. So it's a little bit even with the small
            //  backpack but it does have a slightly higher capacity but it lasts for one less hour.
            // Should you actually use this as an auxiliary storage, it will only last for 5 minutes with items in it.
            // It's not supposed to replace the trash bag.
            // All backpacks seem to be gated at INT 13, which is why I placed it here and not at INT 11 where duffel bag is.
            RecipeRegistry.Register(new Recipe
            {
                INT = 13,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "brokenbag", resultCondition = 0.05f },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "woodpanel" },
                    new RecipeItem(0.0f) { specificId = "woodpanel" },
                    new RecipeItem(0.0f) { specificId = "string" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("nails", 0.5f), destroyItem = false },
                    new RecipeItem(0.0f) { specificId = "canvas" },
                    new RecipeItem(0.0f) { specificId = "canvas" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("hammering", 0.5f), destroyItem = false },
                }
            }, () => ModSettings.CraftableRippedBag);
        }
    }
}