using System.Linq;
using Game.Data;
using UnityEngine;

namespace Game.Combat.Tests
{
    /// <summary>Settings, cards and fights made for the tests, so that changing the sheet does not break them.</summary>
    public static class CombatTestData
    {
        public const int HeroHealth = 20;

        public static Vector2Int Square(int column, int row) => new Vector2Int(column, row);

        public static GameSettings Settings()
        {
            var settings = ScriptableObject.CreateInstance<GameSettings>();
            settings.heroHealth = HeroHealth;
            settings.heroAttackDamage = 2;
            settings.heroMoveDistance = 3;
            settings.heroAttackRange = 1;
            settings.gridWidth = 7;
            settings.gridHeight = 7;
            settings.heroStartRows = 2;
            return settings;
        }

        public static MonsterCard Monster(int health = 5, int speed = 3, int attackDamage = 3)
        {
            var monsterCard = ScriptableObject.CreateInstance<MonsterCard>();
            monsterCard.health = health;
            monsterCard.speed = speed;
            monsterCard.attackDamage = attackDamage;
            monsterCard.moveDistance = 3;
            monsterCard.attackRange = 1;
            return monsterCard;
        }

        public static EncounterMonster At(MonsterCard monsterCard, int column, int row) =>
            new EncounterMonster { monster = monsterCard, square = Square(column, row) };

        public static EncounterDefinition Wild(params EncounterMonster[] encounterMonsters)
        {
            var encounterDefinition = ScriptableObject.CreateInstance<EncounterDefinition>();
            encounterDefinition.encounterType = EncounterType.Wild;
            encounterDefinition.monsters = encounterMonsters;
            return encounterDefinition;
        }

        public static EncounterDefinition Leader(int enemyHeroHealth, Vector2Int enemyHeroSquare,
            params EncounterMonster[] encounterMonsters)
        {
            var encounterDefinition = Wild(encounterMonsters);
            encounterDefinition.encounterType = EncounterType.Leader;
            encounterDefinition.enemyHeroHealth = enemyHeroHealth;
            encounterDefinition.enemyHeroSquare = enemyHeroSquare;
            return encounterDefinition;
        }

        /// <summary>A fight with the player's hero placed, so it is the hero's turn in round 1.</summary>
        public static Encounter Started(EncounterDefinition encounterDefinition, int column = 4, int row = 1)
        {
            var encounter = new Encounter(encounterDefinition, Settings());
            encounter.PerformAction(new PlaceHeroAction(Square(column, row)));
            return encounter;
        }

        public static int PlayerHeroNumber(Encounter encounter) => encounter.FindHero(CombatSide.Player).PieceNumber;

        /// <summary>Ends the turn of whoever has it.</summary>
        public static ActionReport EndTurn(Encounter encounter)
        {
            var activePieceNumber = encounter.TurnOrder.ActivePieceNumber;
            return encounter.FindPiece(activePieceNumber) is HeroPiece
                ? encounter.PerformAction(new EndHeroTurnAction(activePieceNumber))
                : encounter.PerformAction(new TakeMonsterTurnAction());
        }

        /// <summary>What a report says happened, as text, so that two reports can be compared.</summary>
        public static string Describe(ActionReport actionReport) => string.Join("; ",
            actionReport.CombatResults.Select(combatResult => combatResult.GetType().Name + " " + string.Join(",",
                combatResult.GetType().GetProperties().OrderBy(property => property.Name).Select(property =>
                {
                    var value = property.GetValue(combatResult);
                    return value is System.Collections.Generic.IEnumerable<Vector2Int> squares
                        ? string.Join(" ", squares)
                        : value.ToString();
                }))));
    }
}
