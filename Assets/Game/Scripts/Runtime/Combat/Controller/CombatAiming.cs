using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Combat.Controller
{
    /// <summary>
    /// What is open for aiming, the targets it can reach, which one is aimed at, and the first choice of cards that
    /// need two.
    /// </summary>
    public class CombatAiming
    {
        private IReadOnlyList<PlayerActionOption> options = new PlayerActionOption[0];
        private Encounter aimedEncounter;

        public AimingSourceType AimingSourceType { get; private set; }

        /// <summary>The card aimed with, or 0.</summary>
        public int CardNumber { get; private set; }

        /// <summary>The square of the aimed target, or null.</summary>
        public Vector2Int? AimedSquare { get; private set; }

        /// <summary>A square pointed at that is no target, or null.</summary>
        public Vector2Int? RefusedSquare { get; private set; }

        /// <summary>The piece chosen first, while the second choice is made. Else 0.</summary>
        public int FirstChoicePieceNumber { get; private set; }

        /// <summary>Whether something is open that has at least one target.</summary>
        public bool IsAiming => options.Count > 0;

        /// <summary>The squares that light up now.</summary>
        public IReadOnlyList<Vector2Int> TargetSquares => IsChoosingSecond
            ? OptionsOfFirstChoice.Select(option => option.ChosenTargetSquare).Distinct().ToList()
            : options.Select(option => option.Square).Distinct().ToList();

        /// <summary>The option the aimed square stands for, or null. A first choice stands for any of its pairs.</summary>
        public PlayerActionOption AimedOption => !AimedSquare.HasValue
            ? null
            : IsChoosingSecond
                ? OptionsOfFirstChoice.FirstOrDefault(option => option.ChosenTargetSquare == AimedSquare)
                : options.FirstOrDefault(option => option.Square == AimedSquare);

        /// <summary>Whether confirming the aimed target only takes it as the first of two choices.</summary>
        public bool IsAimingFirstOfTwo => !IsChoosingSecond && AimedOption?.ChosenTargetPieceNumber > 0;

        private bool IsChoosingSecond => FirstChoicePieceNumber != 0;

        private IEnumerable<PlayerActionOption> OptionsOfFirstChoice =>
            options.Where(option => option.PieceNumber == FirstChoicePieceNumber);

        /// <summary>
        /// Opens a source, or brings the one that is open up to date. The aim and the first choice stay while the
        /// source, the card and the fight stay the same and they are still targets.
        /// </summary>
        public void Open(Encounter encounter, AimingSourceType aimingSourceType, int heroPieceNumber = 0,
            int cardNumber = 0)
        {
            if (encounter != aimedEncounter || aimingSourceType != AimingSourceType || cardNumber != CardNumber)
                Close();
            aimedEncounter = encounter;
            AimingSourceType = aimingSourceType;
            CardNumber = cardNumber;
            options = aimingSourceType switch
            {
                AimingSourceType.Placement => PlayerActionOptions.ForPlacement(encounter),
                AimingSourceType.Hero => PlayerActionOptions.ForHero(encounter, heroPieceNumber),
                AimingSourceType.Card => PlayerActionOptions.ForCard(encounter, heroPieceNumber, cardNumber),
                _ => new PlayerActionOption[0]
            };
            if (IsChoosingSecond && !OptionsOfFirstChoice.Any())
                FirstChoicePieceNumber = 0;
            if (AimedSquare.HasValue && !TargetSquares.Contains(AimedSquare.Value))
                AimedSquare = null;
        }

        public void Close()
        {
            options = new PlayerActionOption[0];
            AimingSourceType = AimingSourceType.None;
            CardNumber = 0;
            FirstChoicePieceNumber = 0;
            AimedSquare = null;
            RefusedSquare = null;
        }

        public bool IsTarget(Vector2Int square) => TargetSquares.Contains(square);

        /// <summary>Aims at a target. A square that is none takes the aim away, and is remembered as refused.</summary>
        public void PointAt(Vector2Int? square)
        {
            var isTarget = square.HasValue && IsTarget(square.Value);
            AimedSquare = isTarget ? square : null;
            RefusedSquare = isTarget ? null : square;
        }

        /// <summary>
        /// Takes the aimed target. The action to perform, or null when nothing is aimed or a second choice is now
        /// wanted.
        /// </summary>
        public CombatAction Confirm()
        {
            var aimedOption = AimedOption;
            if (aimedOption == null)
                return null;
            if (!IsAimingFirstOfTwo)
                return aimedOption.CombatAction;
            FirstChoicePieceNumber = aimedOption.PieceNumber;
            AimedSquare = null;
            return null;
        }

        /// <summary>Returns from the second choice to the first. False when there was none to return from.</summary>
        public bool TryGoBackToFirstChoice()
        {
            if (!IsChoosingSecond)
                return false;
            FirstChoicePieceNumber = 0;
            AimedSquare = null;
            RefusedSquare = null;
            return true;
        }
    }
}
