using Game.Data;
using SharedEngine.Abilities;

namespace Game.Combat
{
    /// <summary>Places the card's creature on a free square near the hero.</summary>
    [SheetScript("Summon creature")]
    public class SummonCreatureScript : CombatAbilityScript
    {
        internal override ActionRefusal CheckUse(CardAbilityDefinition cardAbility, CombatAbilityContext context)
        {
            var encounter = context.Encounter;
            var square = context.TargetSquare;
            if (!encounter.Grid.Contains(square))
                return ActionRefusal.SquareOutsideGrid;
            if (CombatGrid.Distance(context.User.Square, square) > encounter.Settings.monsterPlacementDistanceFromHero)
                return ActionRefusal.TooFarFromHero;
            if (!encounter.Grid.IsFree(square))
                return ActionRefusal.SquareTaken;
            return encounter.CountMonsters(context.User.Side) >= encounter.MonsterLimit
                ? ActionRefusal.MonsterLimitReached
                : ActionRefusal.None;
        }

        internal override void Perform(Ability ability, CombatAbilityContext context) =>
            context.CombatResults.Add(context.Encounter.AddMonster(context.User.Side,
                (MonsterCard)context.Card.Card, context.TargetSquare, context.Card));
    }
}
