using System.Collections.Generic;
using System.Linq;
using Game.Data;
using SharedEngine.Crafting;

namespace Game.Cards.Editor
{
    /// <summary>Where a card or an effect is used.</summary>
    public static class CardUsage
    {
        /// <summary>The Encounters, enemy decks and sheet tabs that name the card. Empty when it can be deleted.</summary>
        public static List<string> Of(CardDefinition card, GameDatabase database)
        {
            var uses = database.encounters
                .Where(encounter => encounter.monsters.Any(placed => placed.monster == card))
                .Select(encounter => encounter.displayName)
                .Concat(database.enemyDecks
                    .Where(deck => deck.cards.Any(entry => entry.card == card))
                    .Select(deck => deck.displayName))
                .ToList();
            if (card is MonsterCard monster && monster.drops.Length > 0)
            {
                uses.Add("Monster drops tab");
            }

            if (Recipe(card, database) != null)
            {
                uses.Add("Recipes tab");
            }

            return uses;
        }

        /// <summary>The recipe that crafts the card, or null.</summary>
        public static CraftingRecipe Recipe(CardDefinition card, GameDatabase database) =>
            database.recipes.FirstOrDefault(recipe => recipe.outputItems
                .Any(output => output.itemData is CardGameItemData cardGameItem && cardGameItem.card == card));

        public static List<CardDefinition> Of(CardEffectDefinition effect, IEnumerable<CardDefinition> cards) =>
            cards.Where(card => card.effects.Any(entry => entry.effect == effect)).ToList();
    }
}
