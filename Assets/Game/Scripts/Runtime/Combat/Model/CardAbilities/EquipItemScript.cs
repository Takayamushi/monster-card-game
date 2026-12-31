using Game.Data;
using SharedEngine.Abilities;

namespace Game.Combat
{
    /// <summary>Gives the card to the hero or one of their monsters, at any distance.</summary>
    [CardScript("Equip item", ChangesStats = true)]
    public class EquipItemScript : CombatAbilityScript
    {
        internal override ActionRefusal CheckUse(CardAbilityDefinition cardAbility, CombatAbilityContext context)
        {
            if (context.TargetPiece == null)
                return ActionRefusal.PieceNotOnGrid;
            return context.TargetPiece.Side == context.User.Side
                ? ActionRefusal.None
                : ActionRefusal.TargetNotAllowed;
        }

        internal override void Perform(Ability ability, CombatAbilityContext context)
        {
            var target = context.TargetPiece;
            target.Equip(context.Card, ability.AbilityDefinition.abilityEffects);
            context.CombatResults.Add(new CardEquippedResult(target.PieceNumber, context.Card));
            // A card that lowers health can defeat its holder.
            if (target.IsDefeated)
                context.Encounter.DefeatPiece(target, context.CombatResults);
        }
    }
}
