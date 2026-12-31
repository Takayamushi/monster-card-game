using System.Collections.Generic;
using System.Linq;
using Game.Data;
using SharedEngine.Abilities;

namespace Game.Combat
{
    /// <summary>
    /// Applies the ability's effects. A script that splashes or bounces derives from it and finds more pieces.
    /// </summary>
    [CardScript("Change stats", ChangesStats = true)]
    public class ChangeStatsScript : CombatAbilityScript
    {
        internal override ActionRefusal CheckUse(CardAbilityDefinition cardAbility, CombatAbilityContext context)
        {
            var target = context.TargetPiece;
            if (target == null)
                return ActionRefusal.PieceNotOnGrid;

            foreach (var abilityEffect in cardAbility.abilityEffects)
            {
                if (CombatAbilityEffects.Holds(abilityEffect) && !(target is MonsterPiece))
                    return ActionRefusal.TargetNotAllowed;
                if (CombatAbilityEffects.Heals(abilityEffect) && target.Health >= target.MaximumHealth)
                    return ActionRefusal.TargetAtFullHealth;
            }

            return ActionRefusal.None;
        }

        internal override void Perform(Ability ability, CombatAbilityContext context)
        {
            // All are found before anything changes, so defeating the main target does not stop a splash.
            foreach (var piece in FindPieces(context).ToList())
            {
                // The pieces not yet reached are spared once the fight is over.
                if (context.Encounter.IsOver)
                    return;
                foreach (var abilityEffect in ability.AbilityDefinition.abilityEffects)
                {
                    if (piece.IsDefeated)
                        break;
                    ApplyTo(piece, abilityEffect, ability.Source, context);
                }
            }
        }

        /// <summary>The pieces the effects reach, found from the main target.</summary>
        internal virtual IEnumerable<Piece> FindPieces(CombatAbilityContext context) =>
            new[] { context.TargetPiece };

        private static void ApplyTo(Piece piece, AbilityEffect abilityEffect, object source,
            CombatAbilityContext context)
        {
            var isDamage = CombatAbilityEffects.Damages(abilityEffect);
            var healthBefore = piece.Health;
            var damageTaken = 0;
            piece.AbilityOwner.AbilitySystem.ApplyEffect(abilityEffect, source, modifier =>
            {
                if (!isDamage || !CombatAbilityEffects.ChangesHealth(modifier))
                    return modifier.amount;
                damageTaken = Encounter.DamageTaken(piece, (int)-modifier.amount);
                return -damageTaken;
            });

            if (CombatAbilityEffects.Heals(abilityEffect))
                context.CombatResults.Add(new PieceHealedResult(piece.PieceNumber, piece.Health - healthBefore,
                    piece.Health));
            if (CombatAbilityEffects.Holds(abilityEffect))
                context.CombatResults.Add(new PieceHeldResult(piece.PieceNumber, (int)abilityEffect.duration));
            if (isDamage)
                context.Encounter.ReportDamage(piece, damageTaken, context.CombatResults);
            else if (piece.IsDefeated)
                context.Encounter.DefeatPiece(piece, context.CombatResults);
        }
    }
}
