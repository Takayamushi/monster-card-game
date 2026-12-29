using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game.Combat.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.Controller
{
    /// <summary>
    /// Runs the combat interface: keeps it in step with the fight, opens what the player points at or selects, and
    /// ends their turn.
    /// </summary>
    public class CombatHudController : MonoBehaviour
    {
        [SerializeField] private CombatSceneController combatSceneController;
        [SerializeField] private VisualTreeAsset hudTemplate;
        [SerializeField] private VisualTreeAsset handCardTemplate;

        private readonly CombatSelection combatSelection = new CombatSelection();
        private List<HandCardState> handCardStates = new List<HandCardState>();
        private HeroPanelState heroPanelState;

        /// <summary>
        /// What is open was shown again, because it or the fight under it changed. Read <see cref="ShownPieceNumber"/>
        /// and <see cref="IsPlayingTurns"/>.
        /// </summary>
        public event System.Action SelectionShown;

        public CombatHudView CombatHudView { get; private set; }

        /// <summary>The piece that is open, or 0 when none is.</summary>
        public int ShownPieceNumber { get; private set; }

        /// <summary>Whether the turns after the player's are still being played out.</summary>
        public bool IsPlayingTurns { get; private set; }

        private Encounter Encounter => combatSceneController.Encounter;
        private CombatView CombatView => combatSceneController.CombatView;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(CombatSceneController sceneController, VisualTreeAsset template,
            VisualTreeAsset cardTemplate)
        {
            combatSceneController = sceneController;
            hudTemplate = template;
            handCardTemplate = cardTemplate;
        }

        /// <summary>Whether the question about leaving the fight is on screen.</summary>
        public bool IsAskingToLeave => CombatHudView.LeaveFightView.IsAsking;

        /// <summary>What a card press does, for any input.</summary>
        public void PressCard(int cardNumber)
        {
            combatSelection.PressCard(cardNumber);
            ShowSelection();
        }

        /// <summary>What a press on a square does, for any input.</summary>
        public void PressSquare(Vector2Int square)
        {
            combatSelection.PressSquare(square, PieceNumberOn(square));
            ShowSelection();
        }

        /// <summary>
        /// What going back does, for any input: asks first during a fight, and leaves at once when it is over. Does
        /// nothing when the fight was not asked for by another scene.
        /// </summary>
        public void PressBack()
        {
            if (!combatSceneController.CanGoBack)
                return;
            if (IsAskingToLeave)
                KeepFighting();
            else if (Encounter.IsOver && !IsPlayingTurns)
                combatSceneController.GoBack();
            else
                CombatHudView.ShowLeaveQuestion();
        }

        /// <summary>Takes the question about leaving away. The fight is as it was.</summary>
        public void KeepFighting() => CombatHudView.LeaveFightView.Close();

        /// <summary>What the button does: ends the turn, or starts the line-up again once the fight is over.</summary>
        public void PressTurnButton() => CombatHudView.TurnPanelView.Press();

        /// <summary>
        /// Performs an action of the player's hero and plays it on screen. False when it is not allowed, or while
        /// something is still being played.
        /// </summary>
        public bool TryPerform(CombatAction combatAction)
        {
            if (IsPlayingTurns || Encounter.CheckAction(combatAction) != ActionRefusal.None)
                return false;
            IsPlayingTurns = true;
            StartCoroutine(PlayTurns(combatAction));
            return true;
        }

        private void Start()
        {
            CombatHudView = new CombatHudView(CombatView.UiDocument.rootVisualElement, hudTemplate,
                handCardTemplate);
            CombatHudView.TurnPanelView.Pressed += EndTurn;
            CombatHudView.TurnPanelView.PlayAgainPressed += combatSceneController.Restart;
            CombatHudView.TurnPanelView.LeavePressed += combatSceneController.GoBack;
            CombatHudView.LeaveFightView.BackPressed += PressBack;
            CombatHudView.LeaveFightView.KeepFightingPressed += KeepFighting;
            CombatHudView.LeaveFightView.LeavePressed += combatSceneController.GoBack;
            CombatHudView.HandView.CardEntered += cardNumber =>
            {
                combatSelection.HoverCard(cardNumber);
                ShowSelection();
            };
            CombatHudView.HandView.CardLeft += cardNumber =>
            {
                combatSelection.HoverCard(0);
                ShowSelection();
            };
            CombatHudView.HandView.CardPressed += PressCard;
            CombatHudView.BoardPointed += panelShare => HoverSquare(PieceSquareAt(panelShare));
            CombatHudView.BoardLeft += () => HoverSquare(null);
            CombatHudView.BoardPressed += PressBoard;
            CombatHudView.Dismissed += Close;

            combatSceneController.LineUpStarted += StartAgain;
            if (Encounter != null)
                StartAgain();
        }

        private void OnDestroy() => combatSceneController.LineUpStarted -= StartAgain;

        private void Update()
        {
            if (Encounter == null)
                return;
            var combatCommand = CombatKeys.Read();
            if (IsAskingToLeave)
            {
                AnswerLeaveQuestion(combatCommand);
                return;
            }

            if (CombatHudView.TurnPanelView.IsShowingResult && AnswerResult(combatCommand))
                return;

            switch (combatCommand)
            {
                case CombatCommand.PreviousCard:
                    StepThroughHand(-1);
                    break;
                case CombatCommand.NextCard:
                    StepThroughHand(1);
                    break;
                case CombatCommand.Up:
                    MoveCursor(Vector2Int.up);
                    break;
                case CombatCommand.Down:
                    MoveCursor(Vector2Int.down);
                    break;
                case CombatCommand.Left:
                    MoveCursor(Vector2Int.left);
                    break;
                case CombatCommand.Right:
                    MoveCursor(Vector2Int.right);
                    break;
                case CombatCommand.Close:
                    Close();
                    break;
                case CombatCommand.EndTurn:
                    PressTurnButton();
                    break;
                case CombatCommand.Back:
                    PressBack();
                    break;
            }
        }

        /// <summary>While the question is open, nothing else on the screen takes keys.</summary>
        private void AnswerLeaveQuestion(CombatCommand combatCommand)
        {
            switch (combatCommand)
            {
                case CombatCommand.Left:
                    CombatHudView.LeaveFightView.FocusKeepFighting();
                    break;
                case CombatCommand.Right:
                    CombatHudView.LeaveFightView.FocusLeave();
                    break;
                case CombatCommand.Confirm:
                    CombatHudView.LeaveFightView.PressFocused();
                    break;
                case CombatCommand.Close:
                case CombatCommand.Back:
                    KeepFighting();
                    break;
            }
        }

        /// <summary>The keys of the result panel. False for a command that is not one of them.</summary>
        private bool AnswerResult(CombatCommand combatCommand)
        {
            switch (combatCommand)
            {
                case CombatCommand.Up:
                    CombatHudView.TurnPanelView.FocusPlayAgain();
                    return true;
                case CombatCommand.Down:
                    CombatHudView.TurnPanelView.FocusLeave();
                    return true;
                case CombatCommand.Confirm:
                    CombatHudView.TurnPanelView.PressFocusedResult();
                    return true;
                case CombatCommand.EndTurn:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>For another line-up, or the same one from its start.</summary>
        private void StartAgain()
        {
            StopAllCoroutines();
            IsPlayingTurns = false;
            combatSelection.Close();
            CombatHudView.LeaveFightView.Close();
            CombatHudView.HandView.Clear();
            Refresh();
        }

        private void EndTurn()
        {
            if (Encounter.IsOver)
            {
                combatSceneController.Restart();
                return;
            }

            var hero = Encounter.FindHero(CombatSide.Player);
            if (IsPlayingTurns || Encounter.TurnOrder.ActivePieceNumber != hero?.PieceNumber)
                return;
            IsPlayingTurns = true;
            StartCoroutine(PlayTurns(new EndHeroTurnAction(hero.PieceNumber)));
        }

        /// <summary>Plays an action and everything that follows it, up to the player's next turn.</summary>
        private IEnumerator PlayTurns(CombatAction combatAction)
        {
            var encounter = Encounter;
            while (combatAction != null)
            {
                // Before the action, so that the screen shows whose turn is being played.
                Refresh();
                var actionReport = encounter.PerformAction(combatAction);
                if (!actionReport.IsAllowed)
                {
                    Debug.LogError($"{combatAction.GetType().Name} was refused: {actionReport.ActionRefusal}.", this);
                    break;
                }

                yield return CombatView.Play(encounter, actionReport.CombatResults);
                combatAction = CombatTurnLoop.NextAutomaticAction(encounter,
                    combatSceneController.ShownLineUp.enemyAiTemplate);
            }

            IsPlayingTurns = false;
            Refresh();
        }

        /// <summary>Reads the fight into everything on screen.</summary>
        private void Refresh()
        {
            var encounter = Encounter;
            var turnOrder = encounter.TurnOrder;
            var hero = encounter.FindHero(CombatSide.Player);
            var piles = encounter.CardsOf(CombatSide.Player).Piles;
            var isHeroTurn = !encounter.IsOver && hero != null && turnOrder.ActivePieceNumber == hero.PieceNumber;
            var canAct = isHeroTurn && !IsPlayingTurns;

            handCardStates = piles.Hand
                .Select(card => new HandCardState(card,
                    canAct
                        ? encounter.CheckCard(hero.PieceNumber, card.CardNumber)
                        : ActionRefusal.NotThisPiecesTurn,
                    card.ManaCost > (hero?.Mana ?? 0)))
                .ToList();

            var settings = encounter.Settings;
            heroPanelState = new HeroPanelState
            {
                health = hero?.Health ?? 0,
                maximumHealth = hero?.MaximumHealth ?? settings.heroHealth,
                mana = hero?.Mana ?? 0,
                manaOfTurn = hero?.ManaOfTurn(turnOrder.Round) ?? 0,
                maximumMana = hero?.MaximumMana ?? settings.maximumMana,
                isMoveReady = isHeroTurn && !turnOrder.HasMoved,
                isAttackReady = isHeroTurn && !turnOrder.HasAttacked
            };

            CombatHudView.TurnStripView.Show(encounter.EncounterType, turnOrder.TurnStep, turnOrder.Round);
            CombatHudView.TurnPanelView.Show(piles.Deck.Count, piles.DiscardPile.Count, TurnButtonText(),
                encounter.IsOver || canAct);
            ShowWayBack();
            ShowSelection();
        }

        /// <summary>
        /// The way back to the scene that asked for the fight, and who won once everything has been played. Neither is
        /// shown when no scene asked.
        /// </summary>
        private void ShowWayBack()
        {
            var isFinished = Encounter.IsOver && !IsPlayingTurns;
            CombatHudView.LeaveFightView.SetBackShown(combatSceneController.CanGoBack && !isFinished);
            if (isFinished)
                CombatHudView.LeaveFightView.Close();
            if (combatSceneController.CanGoBack && isFinished)
                CombatHudView.TurnPanelView.ShowResult(
                    Encounter.Phase == EncounterPhase.Won ? "You won" : "You lost");
            else
                CombatHudView.TurnPanelView.HideResult();
        }

        private string TurnButtonText()
        {
            if (Encounter.IsOver)
                return "Play again";
            return Encounter.TurnOrder.TurnStep switch
            {
                TurnStep.PlayerHero => "End turn",
                TurnStep.PlayerMonsters => "Monsters act",
                _ => "Enemy\u2019s turn"
            };
        }

        /// <summary>Shows the open card or piece, and what the card would spend.</summary>
        private void ShowSelection()
        {
            var shownState = heroPanelState;
            // An open piece is followed to where it is now; one that left the grid closes.
            var piece = Encounter.FindPiece(combatSelection.PieceNumber);
            var square = combatSelection.PieceNumber != 0 ? piece?.Square : combatSelection.Square;
            var cardIndex = handCardStates.FindIndex(state => state.Card.CardNumber == combatSelection.CardNumber);

            if (cardIndex >= 0)
            {
                var handCardState = handCardStates[cardIndex];
                CombatHudView.DetailsPanelView.ShowCard(handCardState,
                    CardReason.Of(Encounter, handCardState.ActionRefusal, handCardState.Card.RangeFromHero));
                if (handCardState.IsPlayable)
                    shownState.manaToSpend = handCardState.Card.ManaCost;
            }
            else if (piece != null)
            {
                CombatHudView.DetailsPanelView.ShowPiece(piece);
            }
            else
            {
                CombatHudView.DetailsPanelView.Hide();
            }

            CombatHudView.HandView.Show(handCardStates, cardIndex >= 0 ? combatSelection.CardNumber : 0);
            CombatHudView.HeroPanelView.Show(shownState);
            CombatView.Select(square, piece);
            ShownPieceNumber = cardIndex < 0 && piece != null ? piece.PieceNumber : 0;
            SelectionShown?.Invoke();
        }

        private Vector2Int? PieceSquareAt(Vector2 panelShare) =>
            CombatView.TryPickSquare(panelShare, out var square)
            && Encounter.Pieces.Any(piece => piece.Square == square)
                ? square
                : (Vector2Int?)null;

        private int PieceNumberOn(Vector2Int square) =>
            Encounter.Pieces.FirstOrDefault(piece => piece.Square == square)?.PieceNumber ?? 0;

        private void HoverSquare(Vector2Int? square)
        {
            combatSelection.HoverSquare(square, square.HasValue ? PieceNumberOn(square.Value) : 0);
            ShowSelection();
        }

        /// <summary>A press on an empty spot closes what is open.</summary>
        private void PressBoard(Vector2 panelShare)
        {
            var square = PieceSquareAt(panelShare);
            if (square.HasValue)
                PressSquare(square.Value);
            else
                Close();
        }

        private void Close()
        {
            combatSelection.Close();
            ShowSelection();
        }

        private void StepThroughHand(int step)
        {
            if (handCardStates.Count == 0)
                return;
            var index = handCardStates.FindIndex(state => state.Card.CardNumber == combatSelection.CardNumber);
            index = index < 0
                ? step > 0 ? 0 : handCardStates.Count - 1
                : (index + step + handCardStates.Count) % handCardStates.Count;
            combatSelection.Close();
            PressCard(handCardStates[index].Card.CardNumber);
        }

        /// <summary>Moves the selected square, starting from your hero.</summary>
        private void MoveCursor(Vector2Int step)
        {
            var current = Encounter.FindPiece(combatSelection.PieceNumber)?.Square ?? combatSelection.Square;
            var next = current.HasValue
                ? current.Value + step
                : Encounter.FindHero(CombatSide.Player)?.Square ?? Vector2Int.one;
            next.Clamp(Vector2Int.one, new Vector2Int(Encounter.Grid.Width, Encounter.Grid.Height));
            combatSelection.Close();
            PressSquare(next);
        }
    }
}
