using System.Linq;
using Game.Cards;
using Game.Combat;
using Game.Data;
using UnityEngine;
using static Game.Combat.Tests.CombatTestData;

namespace Game.Enemy.Tests
{
    /// <summary>
    /// Fights and AI templates made for the tests. The planner works the same for both heroes, so most tests let it
    /// play the player's hero: that one has the first turn, and its hand is easy to set.
    /// </summary>
    public static class EnemyTestData
    {
        public static readonly HeroPriorityType[] StandardOrder =
        {
            HeroPriorityType.WinNow, HeroPriorityType.StayAlive, HeroPriorityType.PlaceMonster,
            HeroPriorityType.PlayCard, HeroPriorityType.Attack, HeroPriorityType.WalkCloser
        };

        public static EnemyAiTemplate Template(params HeroPriorityType[] heroPriorities)
        {
            var enemyAiTemplate = ScriptableObject.CreateInstance<EnemyAiTemplate>();
            enemyAiTemplate.heroPriorities = heroPriorities;
            enemyAiTemplate.stopsProtectingItselfFromRound = 20;
            return enemyAiTemplate;
        }

        /// <summary>What a hero with the standard priorities does next.</summary>
        public static CombatAction NextAction(Encounter encounter) =>
            HeroPlanner.ChooseNextAction(encounter, Template(StandardOrder));

        /// <summary>A Leader fight with the player's hero on D1, up to three cards in hand and 2 mana.</summary>
        public static Encounter FightAgainstLeader(int enemyHeroHealth, Vector2Int enemyHeroSquare,
            params CardDefinition[] cards) =>
            StartedWithCards(Leader(enemyHeroHealth, enemyHeroSquare), cards);

        public static HeroPiece Hero(Encounter encounter) => encounter.FindHero(CombatSide.Player);

        public static HeroPiece EnemyHero(Encounter encounter) => encounter.FindHero(CombatSide.Enemy);

        /// <summary>Puts a monster on the grid without playing a card for it. Returns its number.</summary>
        public static int Add(Encounter encounter, CombatSide side, MonsterCard monsterCard, int column, int row) =>
            encounter.AddMonster(side, monsterCard, Square(column, row)).PieceNumber;

        /// <summary>The rival of the balancing sheet.</summary>
        public static EncounterDefinition SheetLeader(GameDatabase database) =>
            database.encounters.First(entry => entry.encounterType == EncounterType.Leader);

        public static Encounter RivalAgainstItself(GameDatabase database, int randomSeed) =>
            RivalAgainst(database, DeckList.Of(SheetLeader(database).enemyDeck), randomSeed);

        /// <summary>The Leader fight of the sheet, with the player's hero on a square that differs per seed.</summary>
        public static Encounter RivalAgainst(GameDatabase database, DeckList playerDeck, int randomSeed)
        {
            var encounter = new Encounter(SheetLeader(database), database.settings, playerDeck, randomSeed);
            encounter.PerformAction(new PlaceHeroAction(Square(1 + randomSeed % 7, 1 + randomSeed % 2)));
            return encounter;
        }

        /// <summary>An action as text, so that two actions can be compared.</summary>
        public static string DescribeAction(CombatAction combatAction) => combatAction.GetType().Name + " "
            + string.Join(",", combatAction.GetType().GetProperties().OrderBy(property => property.Name)
                .Select(property => $"{property.Name} {property.GetValue(combatAction)}"));

        /// <summary>Lets the planner play both heroes until the fight or this many rounds are over.</summary>
        public static void PlayBothSides(Encounter encounter, EnemyAiTemplate enemyAiTemplate, int lastRound,
            System.Action<CombatAction, ActionReport> check)
        {
            while (!encounter.IsOver && encounter.TurnOrder.Round <= lastRound)
            {
                var combatAction = encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber) is HeroPiece
                    ? HeroPlanner.ChooseNextAction(encounter, enemyAiTemplate)
                    : new TakeMonsterTurnAction();
                check(combatAction, encounter.PerformAction(combatAction));
            }
        }
    }
}
