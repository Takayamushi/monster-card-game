using UnityEngine;

namespace Game.Data
{
    /// <summary>The Settings tab. A new setting needs a field here.</summary>
    public class GameSettings : ScriptableObject
    {
        [SheetSetting("SET-001")] public int heroHealth;
        [SheetSetting("SET-002")] public int heroAttackDamage;
        [SheetSetting("SET-003")] public int heroMoveDistance;
        [SheetSetting("SET-004")] public int heroAttackRange;
        [SheetSetting("SET-005")] public int gridWidth;
        [SheetSetting("SET-006")] public int gridHeight;
        [SheetSetting("SET-007")] public int monsterPlacementDistanceFromHero;
        [SheetSetting("SET-008")] public int monstersOnGridAtFirst;
        [SheetSetting("SET-009")] public int monstersOnGridAtEnd;
        [SheetSetting("SET-010")] public int startingMana;
        [SheetSetting("SET-011")] public int manaPerTurn;
        [SheetSetting("SET-012")] public int maximumMana;
        [SheetSetting("SET-013")] public int deckSizeLimit;
        [SheetSetting("SET-014")] public int startingHand;
        [SheetSetting("SET-015")] public int cardsDrawnPerTurn;
        [SheetSetting("SET-016")] public float balancePointsPerHealth;
        [SheetSetting("SET-017")] public float balancePointsPerAttack;
        [SheetSetting("SET-018")] public float balancePointsPerMove;
        [SheetSetting("SET-019")] public float balancePointsPerExtraRange;
        [SheetSetting("SET-020")] public float balancePointsPerSpeed;
        [SheetSetting("SET-021")] public float balancePointsPerEffectAmount;
        [SheetSetting("SET-022")] public float allowedBalancePointsDifference;
        [SheetSetting("SET-023")] public int heroStartRows;
        [SheetSetting("SET-024")] public int teamSizeAtStart;
        [SheetSetting("SET-025")] public int teamSizeAtEnd;
        [SheetSetting("SET-026")] public int fightsInZone;
        [SheetSetting("SET-027")] public int puzzlesInZone;
        [SheetSetting("SET-028")] public int sidePathsInZone;
        [SheetSetting("SET-029")] public int zonePlayMinutes;
        [SheetSetting("SET-030")] public int simulatedEncountersPerChange;
        [SheetSetting("SET-031")] public float goodPlacementAdvantage;
        [SheetSetting("SET-032")] public float dominantStrategyWinRate;
        [SheetSetting("SET-033")] public int copiesOfEachMonster;
        [SheetSetting("SET-034")] public int copiesOfEachEquipment;
        [SheetSetting("SET-035")] public int copiesOfEachAbility;
    }
}
