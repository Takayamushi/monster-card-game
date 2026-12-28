using System;
using System.Collections.Generic;
using Game.Cards;
using SharedEngine.Abilities;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>One use of an ability in a fight.</summary>
    public class CombatAbilityContext : AbilityContext
    {
        internal CombatAbilityContext(Encounter encounter, Piece user, CardInstance card, Piece targetPiece,
            Vector2Int targetSquare, Piece chosenTarget, List<CombatResult> combatResults)
            : base(user.AbilityOwner, targetPiece == null
                ? Array.Empty<IAbilitySystemOwner>()
                : new IAbilitySystemOwner[] { targetPiece.AbilityOwner })
        {
            Encounter = encounter;
            User = user;
            Card = card;
            TargetPiece = targetPiece;
            TargetSquare = targetSquare;
            ChosenTarget = chosenTarget;
            CombatResults = combatResults;
        }

        internal Encounter Encounter { get; }

        /// <summary>The hero playing the card, or the monster using its own ability.</summary>
        internal Piece User { get; }

        /// <summary>The card being played. Null for a monster's own ability.</summary>
        internal CardInstance Card { get; }

        /// <summary>The main target. Null when there is none, or no piece has the number asked for.</summary>
        internal Piece TargetPiece { get; }

        /// <summary>Only for cards that use a square.</summary>
        internal Vector2Int TargetSquare { get; }

        /// <summary>Only for cards that steer a monster: the opponent it is to attack.</summary>
        internal Piece ChosenTarget { get; }

        /// <summary>What has happened so far. Null while only checking.</summary>
        internal List<CombatResult> CombatResults { get; }
    }
}
