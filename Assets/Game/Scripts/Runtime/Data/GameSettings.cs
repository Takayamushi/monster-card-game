using System;
using UnityEngine;

namespace Game.Data
{
    /// <summary>The row of the Settings tab that fills a field.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SheetSettingAttribute : Attribute
    {
        public readonly string Id;

        public SheetSettingAttribute(string id) => Id = id;
    }

    /// <summary>The Settings tab. A new setting needs a field here.</summary>
    public class GameSettings : ScriptableObject
    {
        [SheetSetting("SET-001")] public int heroHealth;
        [SheetSetting("SET-002")] public int heroAttack;
        [SheetSetting("SET-003")] public int heroMove;
        [SheetSetting("SET-004")] public int heroRange;
        [SheetSetting("SET-005")] public int gridWidth;
        [SheetSetting("SET-006")] public int gridHeight;
        [SheetSetting("SET-007")] public int placementDistance;
        [SheetSetting("SET-008")] public int monstersOnGridAtFirst;
        [SheetSetting("SET-009")] public int monstersOnGridAtEnd;
        [SheetSetting("SET-010")] public int startingMana;
        [SheetSetting("SET-011")] public int manaPerTurn;
        [SheetSetting("SET-012")] public int highestMana;
        [SheetSetting("SET-013")] public int deckSizeLimit;
        [SheetSetting("SET-014")] public int startingHand;
        [SheetSetting("SET-015")] public int cardsDrawnPerTurn;
        [SheetSetting("SET-016")] public float pointsPerHealth;
        [SheetSetting("SET-017")] public float pointsPerAttack;
        [SheetSetting("SET-018")] public float pointsPerMove;
        [SheetSetting("SET-019")] public float pointsPerExtraRange;
        [SheetSetting("SET-020")] public float pointsPerSpeed;
        [SheetSetting("SET-021")] public float pointsPerEffectAmount;
        [SheetSetting("SET-022")] public float allowedPointsDifference;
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
    }
}
