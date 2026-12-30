using Game.Interface.View;
using System.Linq;
using Game.Combat.View;
using Game.Data;
using UnityEngine;

namespace Game.Combat.Controller
{
    /// <summary>Turns what is aimed at into the marks on the board and the words of the panel on the right.</summary>
    public class CombatAimPresenter
    {
        private readonly AimMarksView aimMarksView;
        private readonly AimPanelView aimPanelView;

        public CombatAimPresenter(AimMarksView aimMarksView, AimPanelView aimPanelView)
        {
            this.aimMarksView = aimMarksView;
            this.aimPanelView = aimPanelView;
        }

        /// <summary>Keeps the marks over their squares.</summary>
        public void Place() => aimMarksView.Place();

        public void Dispose() => aimMarksView.Dispose();

        public void Hide()
        {
            aimMarksView.Hide();
            aimPanelView.Hide();
        }

        public void Show(Encounter encounter, CombatAiming combatAiming, InputDeviceType inputDeviceType,
            bool isDragging)
        {
            if (!combatAiming.IsAiming)
            {
                Hide();
                return;
            }

            var hero = encounter.FindHero(CombatSide.Player);
            var aimPicture = new AimPicture { AimedSquare = combatAiming.AimedSquare };
            foreach (var square in combatAiming.TargetSquares)
            {
                if (encounter.Grid.IsFree(square))
                    aimPicture.LitSquares.Add(square);
                else
                    aimPicture.BracketSquares.Add(square);
            }

            if (combatAiming.AimingSourceType == AimingSourceType.Hero)
                aimPicture.OpenSquare = hero.Square;
            else if (combatAiming.FirstChoicePieceNumber != 0)
                aimPicture.OpenSquare = encounter.FindPiece(combatAiming.FirstChoicePieceNumber)?.Square;

            ShowRefusal(aimPicture, encounter, combatAiming);
            var aimedOption = combatAiming.AimedOption;
            if (aimedOption != null && !combatAiming.IsAimingFirstOfTwo)
                AimPictureReader.Read(aimPicture, encounter, aimedOption.CombatAction);

            aimMarksView.Show(encounter, aimPicture);
            ShowPanel(encounter, combatAiming, inputDeviceType, isDragging, aimPicture);
        }

        private static void ShowRefusal(AimPicture aimPicture, Encounter encounter, CombatAiming combatAiming)
        {
            // Every square is open for reading while the hero has still to be placed.
            if (!combatAiming.RefusedSquare.HasValue
                || combatAiming.AimingSourceType == AimingSourceType.Placement)
                return;

            var square = combatAiming.RefusedSquare.Value;
            var heroPieceNumber = encounter.FindHero(CombatSide.Player).PieceNumber;
            var actionRefusal = combatAiming.AimingSourceType == AimingSourceType.Hero
                ? PlayerActionOptions.RefusalForHeroAt(encounter, heroPieceNumber, square)
                : PlayerActionOptions.RefusalForCardAt(encounter, heroPieceNumber, combatAiming.CardNumber, square,
                    combatAiming.FirstChoicePieceNumber);
            var word = CardReason.OfTarget(actionRefusal);
            if (word.Length == 0)
                return;
            aimPicture.RefusedSquare = square;
            aimPicture.RefusedWord = word;
        }

        private void ShowPanel(Encounter encounter, CombatAiming combatAiming, InputDeviceType inputDeviceType,
            bool isDragging, AimPicture aimPicture)
        {
            string title;
            string instruction;
            string actionName;
            var aimedOption = combatAiming.AimedOption;
            switch (combatAiming.AimingSourceType)
            {
                case AimingSourceType.Placement:
                    title = AimText.PlacementTitle;
                    instruction = AimText.PlacementInstruction;
                    actionName = AimText.StartHere;
                    break;
                case AimingSourceType.Hero:
                    title = AimText.HeroTitle;
                    instruction = AimText.HeroInstruction(encounter.TurnOrder.HasMoved,
                        encounter.TurnOrder.HasAttacked);
                    var isAttack = aimedOption != null
                        ? aimedOption.PieceNumber != 0
                        : aimPicture.LitSquares.Count == 0;
                    actionName = isAttack ? AimText.Attack : AimText.WalkHere;
                    break;
                default:
                    var card = encounter.CardsOf(CombatSide.Player).Piles.FindInHand(combatAiming.CardNumber);
                    title = card.Card.displayName;
                    instruction = combatAiming.FirstChoicePieceNumber != 0
                        ? AimText.SecondChoiceInstruction
                        : AimText.CardInstruction(card.Card, card.RangeFromHero,
                            encounter.Settings.monsterPlacementDistanceFromHero);
                    actionName = card.Card is MonsterCard ? AimText.PlaceIt
                        : combatAiming.IsAimingFirstOfTwo ? AimText.ChooseIt
                        : AimText.PlayIt;
                    break;
            }

            var prompts = AimText.Prompts(inputDeviceType, actionName,
                combatAiming.AimingSourceType != AimingSourceType.Placement, isDragging,
                aimPicture.LitSquares.Any());
            aimPanelView.Show(title, instruction, aimPicture.Result, prompts);
        }
    }
}
