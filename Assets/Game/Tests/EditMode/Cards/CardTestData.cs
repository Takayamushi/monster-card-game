using System.Linq;
using Game.Data;
using UnityEngine;

namespace Game.Cards.Tests
{
    /// <summary>Settings and cards made for the tests.</summary>
    public static class CardTestData
    {
        public static GameSettings Settings()
        {
            var settings = ScriptableObject.CreateInstance<GameSettings>();
            settings.deckSizeLimit = 20;
            settings.startingHand = 3;
            settings.copiesOfEachMonster = 1;
            settings.copiesOfEachEquipment = 2;
            settings.copiesOfEachAbility = 2;
            return settings;
        }

        public static CardDefinition Card<TCard>() where TCard : CardDefinition
        {
            var card = ScriptableObject.CreateInstance<TCard>();
            card.cardStatSet = CombatStatSets.Card(null, 0, 0);
            return card;
        }

        public static CardInstance[] Instances(int count) => Enumerable.Range(1, count)
            .Select(cardNumber => new CardInstance(cardNumber, Card<MonsterCard>())).ToArray();
    }
}
