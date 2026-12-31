using Game.Interface.Controller;
using Game.Interface.View;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game.Combat.View;
using Game.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.Controller
{
    /// <summary>
    /// Runs the combat interface: keeps it in step with the fight, turns every input into opening, aiming, confirming
    /// and going back, and ends the turn.
    /// </summary>
    public class CombatHudController : MonoBehaviour
    {
        [SerializeField] private CombatSceneController combatSceneController;
        [SerializeField] private VisualTreeAsset hudTemplate;
        [SerializeField] private VisualTreeAsset handCardTemplate;
        [SerializeField] private EncounterMenuController encounterMenuController;

        private readonly CombatSelection combatSelection = new CombatSelection();
        private List<HandCardState> handCardStates = new List<HandCardState>();
        private readonly CombatAiming combatAiming = new CombatAiming();
        private readonly InputDeviceTracker inputDeviceTracker = new InputDeviceTracker();
        private HeroPanelState heroPanelState;
        private CombatAimPresenter combatAimPresenter;
        private bool isDragging;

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

        /// <summary>What is open for aiming now. Only read.</summary>
        public CombatAiming CombatAiming => combatAiming;

        /// <summary>The input used last, which names the buttons on screen.</summary>
        public InputDeviceType InputDeviceType => inputDeviceTracker.InputDeviceType;

        private Encounter Encounter => combatSceneController.Encounter;
        private CombatView CombatView => combatSceneController.CombatView;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(CombatSceneController sceneController, VisualTreeAsset template,
            VisualTreeAsset cardTemplate, EncounterMenuController menuController)
        {
            encounterMenuController = menuController;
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
            combatAiming.PointAt(null);
            ShowSelection();
        }

        /// <summary>What a press on a square does, for any input.</summary>
        public void PressSquare(Vector2Int square)
        {
            combatSelection.PressSquare(square, PieceNumberOn(square));
            ShowSelection();
        }

        /// <summary>Shows the button names of another input.</summary>
        public void UseInputDevice(InputDeviceType inputDeviceType)
        {
            if (!inputDeviceTracker.Use(inputDeviceType))
                return;
            ShowInputGlyphs();
            ShowSelection();
        }

        /// <summary>
        /// What pointing at a square does, or at nothing for null. While aiming it moves the aim; otherwise it shows
        /// the piece there for as long as it is pointed at.
        /// </summary>
        public void PointAtSquare(Vector2Int? square)
        {
            if (!combatAiming.IsAiming)
            {
                var pieceNumber = square.HasValue ? PieceNumberOn(square.Value) : 0;
                combatSelection.HoverSquare(pieceNumber != 0 ? square : null, pieceNumber);
                ShowSelection();
                return;
            }

            if (square.HasValue && (square == combatAiming.AimedSquare || square == combatAiming.RefusedSquare))
                return;
            combatAiming.PointAt(square);
            // While the hero is still to be placed, the enemies can be read by pointing at them.
            var readPieceNumber = square.HasValue
                                  && combatAiming.AimingSourceType == AimingSourceType.Placement
                ? PieceNumberOn(square.Value)
                : 0;
            combatSelection.HoverSquare(readPieceNumber != 0 ? square : null, readPieceNumber);
            ShowSelection();
        }

        /// <summary>
        /// What a press on a square does. A mouse does what is aimed at at once; a finger aims first and does it on the
        /// second press.
        /// </summary>
        public void PressTarget(Vector2Int square, bool isTouch = false)
        {
            if (!combatAiming.IsAiming)
            {
                if (PieceNumberOn(square) != 0)
                    PressSquare(square);
                else
                    Close();
                return;
            }

            if (combatAiming.IsTarget(square))
            {
                var wasAimed = combatAiming.AimedSquare == square;
                PointAtSquare(square);
                if (!isTouch || wasAimed)
                    ConfirmAim();
                return;
            }

            if (combatAiming.AimingSourceType == AimingSourceType.Placement)
            {
                if (PieceNumberOn(square) != 0)
                    PressSquare(square);
            }
            else if (combatAiming.AimingSourceType == AimingSourceType.Hero
                     && square == Encounter.FindHero(CombatSide.Player).Square)
            {
                Close();
            }
            else
            {
                PointAtSquare(square);
            }
        }

        /// <summary>
        /// Does what is aimed at, or takes it as the first of two choices. A card closes once it is played; the hero
        /// stays open.
        /// </summary>
        public void ConfirmAim()
        {
            var combatAction = combatAiming.Confirm();
            if (combatAction == null)
            {
                ShowSelection();
                return;
            }

            if (combatAction is PlayCardAction)
                combatSelection.Close();
            TryPerform(combatAction);
        }

        /// <summary>Goes back one step: to the first of two choices, else closes what is open.</summary>
        public void GoBackStep()
        {
            if (combatAiming.TryGoBackToFirstChoice())
                ShowSelection();
            else
                Close();
        }

        /// <summary>A card starts to be dragged from the hand. One that cannot be played stays where it is.</summary>
        public void StartDrag(int cardNumber)
        {
            var cardIndex = handCardStates.FindIndex(state => state.Card.CardNumber == cardNumber);
            if (IsPlayingTurns || cardIndex < 0 || !handCardStates[cardIndex].IsPlayable)
                return;
            if (combatSelection.PinnedCardNumber != cardNumber)
                combatSelection.PressCard(cardNumber);
            combatSelection.HoverCard(0);
            combatAiming.PointAt(null);
            isDragging = true;
            ShowSelection();
        }

        /// <summary>The dragged card is over a square, or off the board for null.</summary>
        public void DragOver(Vector2Int? square)
        {
            if (isDragging)
                PointAtSquare(square);
        }

        /// <summary>
        /// Lets the dragged card go. On a lit target it is played, off the board it is closed, and elsewhere it stays
        /// open.
        /// </summary>
        public void DropCard(Vector2Int? square)
        {
            if (!isDragging)
                return;
            EndDrag();
            if (!square.HasValue)
                Close();
            else if (combatAiming.IsTarget(square.Value))
                PressTarget(square.Value);
            else
                ShowSelection();
        }

        /// <summary>Lets a dragged card go back to the hand, for a menu that opens over the fight.</summary>
        public void CancelDrag()
        {
            if (!isDragging)
                return;
            EndDrag();
            ShowSelection();
        }

        /// <summary>Does what a key or gamepad button asks for.</summary>
        public void Run(CombatCommand combatCommand)
        {
            // While the menu is open, nothing in the fight takes keys.
            if (encounterMenuController.IsOpen)
            {
                encounterMenuController.Perform(combatCommand);
                return;
            }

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
                    Step(Vector2Int.up);
                    break;
                case CombatCommand.Down:
                    Step(Vector2Int.down);
                    break;
                case CombatCommand.Left:
                    Step(Vector2Int.left);
                    break;
                case CombatCommand.Right:
                    Step(Vector2Int.right);
                    break;
                case CombatCommand.Confirm:
                    Confirm();
                    break;
                case CombatCommand.Close:
                    GoBackStep();
                    break;
                case CombatCommand.Escape:
                    if (IsSomethingOpen)
                        GoBackStep();
                    else
                        encounterMenuController.Open();
                    break;
                case CombatCommand.Menu:
                    encounterMenuController.Open();
                    break;
                case CombatCommand.EndTurn:
                    PressTurnButton();
                    break;
                case CombatCommand.Back:
                    PressBack();
                    break;
            }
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
            encounterMenuController.Show(CombatHudView);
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
            CombatHudView.HandView.CardDragStarted += StartDrag;
            CombatHudView.HandView.CardDragged += FollowDrag;
            CombatHudView.HandView.CardDropped += DropCardAt;
            CombatHudView.HandView.CardDragCancelled += cardNumber =>
            {
                EndDrag();
                ShowSelection();
            };
            CombatHudView.BoardPointed += panelShare => PointAtSquare(SquareAt(panelShare));
            CombatHudView.BoardLeft += () => PointAtSquare(null);
            CombatHudView.BoardPressed += PressBoard;
            CombatHudView.Dismissed += GoBackStep;
            combatAimPresenter = new CombatAimPresenter(CombatHudView.CreateAimMarksView(CombatView),
                CombatHudView.AimPanelView);

            combatSceneController.LineUpStarted += StartAgain;
            if (Encounter != null)
                StartAgain();
        }

        private void OnDestroy()
        {
            combatSceneController.LineUpStarted -= StartAgain;
            combatAimPresenter?.Dispose();
        }

        private void Update()
        {
            if (Encounter == null)
                return;
            if (inputDeviceTracker.Poll())
            {
                ShowInputGlyphs();
                ShowSelection();
            }

            // Settings reads its own keys.
            if (encounterMenuController.HoldsInput)
                return;

            var combatCommand = CombatKeys.Read();
            if (combatCommand != CombatCommand.None)
                Run(combatCommand);
        }

        // After the camera has moved.
        private void LateUpdate()
        {
            if (CombatHudView != null)
                CombatView.BoardCamera.BottomGapShare = CombatHudView.BottomGapShare;
            combatAimPresenter?.Place();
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
                case CombatCommand.Escape:
                case CombatCommand.Back:
                    KeepFighting();
                    break;
            }
        }

        /// <summary>Whether a card, piece or square is shown, which Esc closes before it opens the menu.</summary>
        private bool IsSomethingOpen =>
            combatSelection.CardNumber != 0 || combatSelection.PieceNumber != 0 || combatSelection.Square.HasValue;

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
            EndDrag();
            combatAiming.Close();
            combatAimPresenter.Hide();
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
            if (combatAiming.IsAiming)
                combatSelection.Close();
            IsPlayingTurns = true;
            StartCoroutine(PlayTurns(new EndHeroTurnAction(hero.PieceNumber)));
        }

        /// <summary>Plays an action and everything that follows it, up to the player's next turn.</summary>
        private IEnumerator PlayTurns(CombatAction combatAction)
        {
            var encounter = Encounter;
            while (combatAction != null)
            {
                // Nothing happens while a menu is open over the fight.
                while (CombatView.IsPlaybackPaused)
                    yield return null;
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
            var isPlacing = encounter.Phase == EncounterPhase.PlacingHero;
            var isHeroTurn = !encounter.IsOver && hero != null && turnOrder.ActivePieceNumber == hero.PieceNumber;
            var canAct = isHeroTurn && !IsPlayingTurns;

            handCardStates = piles.Hand
                .Select(card => new HandCardState(card,
                    canAct
                        ? encounter.CheckCard(hero.PieceNumber, card.CardNumber)
                        : ActionRefusal.NotThisPiecesTurn,
                    card.ManaCost > (hero?.Mana ?? encounter.Settings.startingMana)))
                .ToList();

            var settings = encounter.Settings;
            heroPanelState = new HeroPanelState
            {
                // Before the hero is placed, the panel shows what it starts with.
                health = hero?.Health ?? settings.heroHealth,
                maximumHealth = hero?.MaximumHealth ?? settings.heroHealth,
                mana = hero?.Mana ?? settings.startingMana,
                manaOfTurn = hero?.ManaOfTurn(turnOrder.Round) ?? settings.startingMana,
                maximumMana = hero?.MaximumMana ?? settings.maximumMana,
                isMoveReady = isPlacing || isHeroTurn && !turnOrder.HasMoved,
                isAttackReady = isPlacing || isHeroTurn && !turnOrder.HasAttacked
            };

            CombatHudView.TurnStripView.Show(encounter.EncounterType, turnOrder.TurnStep, turnOrder.Round, !isPlacing);
            CombatHudView.TurnPanelView.Show(piles.Deck.Count, piles.DiscardPile.Count, TurnButtonText(),
                encounter.IsOver || canAct);
            ShowWayBack();
            ShowInputGlyphs();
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
            if (Encounter.Phase == EncounterPhase.PlacingHero)
                return "Choose a square";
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
            UpdateAiming();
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
            if (combatAiming.IsAiming)
                ShowAimedPieces(piece);
            else
                CombatView.Select(square, piece);
            combatAimPresenter.Show(Encounter, combatAiming, InputDeviceType, isDragging);
            // The monster plan has the same place on screen as the panel of the aim, so never both.
            ShownPieceNumber = !combatAiming.IsAiming && cardIndex < 0 && piece != null ? piece.PieceNumber : 0;
            SelectionShown?.Invoke();
        }

        /// <summary>Opens for aiming what is kept open, if it is something the player can use now.</summary>
        private void UpdateAiming()
        {
            var encounter = Encounter;
            if (encounter.IsOver || IsPlayingTurns)
            {
                combatAiming.Close();
                return;
            }

            if (encounter.Phase == EncounterPhase.PlacingHero)
            {
                combatAiming.Open(encounter, AimingSourceType.Placement);
                return;
            }

            var hero = encounter.FindHero(CombatSide.Player);
            if (hero == null || encounter.TurnOrder.ActivePieceNumber != hero.PieceNumber)
                combatAiming.Close();
            else if (combatSelection.PinnedCardNumber != 0)
                combatAiming.Open(encounter, AimingSourceType.Card, hero.PieceNumber,
                    combatSelection.PinnedCardNumber);
            else if (combatSelection.PinnedPieceNumber == hero.PieceNumber)
                combatAiming.Open(encounter, AimingSourceType.Hero, hero.PieceNumber);
            else
                combatAiming.Close();
        }

        /// <summary>Keeps the badges of the targets and of what is open, and names the piece aimed at.</summary>
        private void ShowAimedPieces(Piece openPiece)
        {
            var aimedPiece = combatAiming.AimedSquare.HasValue
                ? Encounter.Grid.PieceAt(combatAiming.AimedSquare.Value)
                : null;
            var litPieceNumbers = Encounter.Pieces
                .Where(piece => combatAiming.IsTarget(piece.Square)
                                || piece.PieceNumber == combatAiming.FirstChoicePieceNumber
                                || combatAiming.AimingSourceType == AimingSourceType.Hero
                                && piece.PieceNumber == combatSelection.PinnedPieceNumber)
                .Select(piece => piece.PieceNumber)
                .ToList();
            // With nothing aimed at, the piece that is open stays named.
            var detailedPiece = aimedPiece ?? (combatAiming.AimedSquare.HasValue ? null : openPiece);
            CombatView.Select(null, detailedPiece, litPieceNumbers);
        }

        private void ShowInputGlyphs()
        {
            switch (InputDeviceType)
            {
                case InputDeviceType.Gamepad:
                    CombatHudView.HandView.ShowGlyphs("LB", "RB");
                    CombatHudView.TurnPanelView.ShowGlyph("Y", true);
                    break;
                case InputDeviceType.Keyboard:
                    CombatHudView.HandView.ShowGlyphs("Q", "E");
                    CombatHudView.TurnPanelView.ShowGlyph("T");
                    break;
                default:
                    CombatHudView.HandView.ShowGlyphs(null, null);
                    CombatHudView.TurnPanelView.ShowGlyph(null);
                    break;
            }
        }

        /// <summary>The square a point of the screen stands for. A lit target comes first while aiming.</summary>
        private Vector2Int? SquareAt(Vector2 panelShare)
        {
            var isFound = combatAiming.IsAiming
                ? CombatView.TryPickTarget(panelShare, combatAiming.TargetSquares, out var square)
                : CombatView.TryPickSquare(panelShare, out square);
            return isFound ? square : (Vector2Int?)null;
        }

        private int PieceNumberOn(Vector2Int square) =>
            Encounter.Pieces.FirstOrDefault(piece => piece.Square == square)?.PieceNumber ?? 0;

        /// <summary>
        /// A press on the board. Off it, or on an empty spot with nothing to aim, closes what is open.
        /// </summary>
        private void PressBoard(Vector2 panelShare, bool isTouch)
        {
            if (isDragging)
                return;
            UseInputDevice(isTouch ? InputDeviceType.Touch : InputDeviceType.Mouse);
            var square = SquareAt(panelShare);
            if (square.HasValue)
                PressTarget(square.Value, isTouch);
            else
                Close();
        }

        private void FollowDrag(int cardNumber, Vector2 panelPosition)
        {
            if (!isDragging)
                return;
            DragOver(SquareAt(CombatHudView.ShareOf(panelPosition)));
            CombatHudView.CardDragView.Show(CombatHudView.HandView.TopOfCard(cardNumber), panelPosition);
        }

        private void DropCardAt(int cardNumber, Vector2 panelPosition) =>
            DropCard(SquareAt(CombatHudView.ShareOf(panelPosition)));

        private void EndDrag()
        {
            isDragging = false;
            CombatHudView.CardDragView.Hide();
        }

        private void Close()
        {
            combatSelection.Close();
            combatAiming.PointAt(null);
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

        /// <summary>Where aiming with keys starts: the piece chosen first, else the hero.</summary>
        private Vector2Int OriginSquare =>
            Encounter.FindPiece(combatAiming.FirstChoicePieceNumber)?.Square
            ?? Encounter.FindHero(CombatSide.Player)?.Square
            ?? new Vector2Int((Encounter.Grid.Width + 1) / 2, 1);

        /// <summary>
        /// A direction goes to the next lit target that way. With nothing to aim it moves over the board to read the
        /// pieces.
        /// </summary>
        private void Step(Vector2Int direction)
        {
            if (!combatAiming.IsAiming)
            {
                MoveCursor(direction);
                return;
            }

            // The start squares are side by side, so placing moves one square at a time, onto enemies too.
            if (combatAiming.AimingSourceType == AimingSourceType.Placement)
            {
                var current = combatAiming.AimedSquare ?? combatAiming.RefusedSquare;
                PointAtSquare(current.HasValue
                    ? OnGrid(current.Value + direction)
                    : TargetStepper.Nearest(combatAiming.TargetSquares, OriginSquare));
                return;
            }

            var next = TargetStepper.Next(combatAiming.TargetSquares, combatAiming.AimedSquare ?? OriginSquare,
                direction);
            if (!next.HasValue && !combatAiming.AimedSquare.HasValue)
                next = TargetStepper.Nearest(combatAiming.TargetSquares, OriginSquare);
            if (next.HasValue)
                PointAtSquare(next);
        }

        /// <summary>
        /// A first press while aiming goes to the nearest target, so nothing is done unseen. With nothing open it opens
        /// your hero.
        /// </summary>
        private void Confirm()
        {
            if (combatAiming.IsAiming)
            {
                if (combatAiming.AimedSquare.HasValue)
                    ConfirmAim();
                else
                    PointAtSquare(TargetStepper.Nearest(combatAiming.TargetSquares, OriginSquare));
                return;
            }

            var hero = Encounter.FindHero(CombatSide.Player);
            var isElsewhere = combatSelection.CardNumber != 0
                              || combatSelection.Square.HasValue && combatSelection.PieceNumber != hero?.PieceNumber;
            if (IsPlayingTurns || hero == null || isElsewhere
                || combatSelection.PinnedPieceNumber == hero.PieceNumber)
                return;
            combatSelection.Close();
            PressSquare(hero.Square);
        }

        /// <summary>Moves the read square, starting from your hero. It shows a piece without opening it.</summary>
        private void MoveCursor(Vector2Int step)
        {
            var current = Encounter.FindPiece(combatSelection.PieceNumber)?.Square ?? combatSelection.Square;
            var next = current.HasValue
                ? current.Value + step
                : Encounter.FindHero(CombatSide.Player)?.Square ?? Vector2Int.one;
            next = OnGrid(next);
            combatSelection.Close();
            combatSelection.HoverSquare(next, PieceNumberOn(next));
            ShowSelection();
        }

        private Vector2Int OnGrid(Vector2Int square)
        {
            square.Clamp(Vector2Int.one, new Vector2Int(Encounter.Grid.Width, Encounter.Grid.Height));
            return square;
        }
    }
}
