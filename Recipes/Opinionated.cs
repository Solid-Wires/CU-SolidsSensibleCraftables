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
            }, () => ModSettings.CraftableLegPouch);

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
            }, () => ModSettings.CraftableSmallBackpack);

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
            }, () => ModSettings.CraftableBandolier);

            // Ability to create the medkit.
            //  Extremely powerful auxiliary storage item! But it doesn't feel late-game like grav bags are.
            //  This storage item is really hard to balance.
            //  The recipe you use to craft one cuts its durability in half to 2 hours, but pretty much performs
            //   almost as well as the real thing.
            // Why does it use processed copper? Because apparently copper has antimicrobial properties.
            //  https://en.wikipedia.org/wiki/Antimicrobial_properties_of_copper
            RecipeRegistry.Register(new Recipe
            {
                INT = 14,
                category = Recipes.RecipeCategory.Medicine,
                result = new RecipeResult { id = "medkit", resultCondition = 0.5f },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.0f) { specificId = "plasticchunk" },
                    new RecipeItem(0.0f) { specificId = "processedcopper" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { specificId = "scrappanel" },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting"), destroyItem = false },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("nails"), destroyItem = false },
                    new RecipeItem(0.0f) { specificId = "biochem", isLiquid = true, minimumCondition = 40.0f },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("hammering"), destroyItem = false },
                }
            }, () => ModSettings.CraftableBandolier);

            // Ability to create the mp3 player.
            //  A bit of a silly item, but I get why someone would like to at least be able to craft one. But
            //  what would it actually take to create an mp3 player?
            // I don't want to make it too difficult to craft since its not important to the game's progression
            //  whatsoever. But I still want it to kind of make sense.
            // Batteries not included.
            // Only consumes a circuit board and wires. It only shaves off scrap metal and flexiglass since it's so tiny.
            RecipeRegistry.Register(new Recipe
            {
                INT = 8,
                category = Recipes.RecipeCategory.Utilities,
                result = new RecipeResult { id = "mp3player" },
                items = new List<RecipeItem>
                {
                    new RecipeItem(0.05f) { specificId = "scrapmetal", destroyItem = false },
                    new RecipeItem(0.1f) { specificId = "flexiglass", destroyItem = false },
                    new RecipeItem(0.3f) { specificId = "circuitboard",},
                    new RecipeItem(0.0f) { specificId = "bundleofwires" },
                    new RecipeItem(0.0f) { specificId = "biochem", isLiquid = true, minimumCondition = 5.0f },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("cutting", 0.5f), destroyItem = false },
                    new RecipeItem(0.0f) { quality = new CraftingQuality("hammering", 0.5f), destroyItem = false },
                }
            }, () => ModSettings.CraftableBandolier);
        }
    }
}