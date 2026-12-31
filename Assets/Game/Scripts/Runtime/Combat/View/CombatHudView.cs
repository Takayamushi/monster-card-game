using System;
using Game.Interface.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>
    /// The interface over the board: its parts, and the pointer on the board behind them. Points on the board are given
    /// as a share of the panel from its top left corner.
    /// </summary>
    public class CombatHudView
    {
        private const string LayerClass = "combat-hud-layer";

        private readonly VisualElement layer;

        public CombatHudView(VisualElement root, VisualTreeAsset hudTemplate, VisualTreeAsset handCardTemplate)
        {
            layer = hudTemplate.Instantiate();
            layer.AddToClassList(LayerClass);
            layer.pickingMode = PickingMode.Ignore;
            root.Add(layer);

            HandView = new HandView(layer, handCardTemplate);
            HeroPanelView = new HeroPanelView(layer);
            TurnPanelView = new TurnPanelView(layer);
            TurnStripView = new TurnStripView(layer);
            DetailsPanelView = new DetailsPanelView(layer);
            LeaveFightView = new LeaveFightView(layer);
            AimPanelView = new AimPanelView(layer);
            CardDragView = layer.Q<CardDragView>("card-drag");
            EncounterMenuView = new EncounterMenuView(layer);
            Layer = layer;

            var board = layer.Q("board-pointer");
            board.RegisterCallback<PointerMoveEvent>(pointer =>
            {
                if (pointer.pointerType == UnityEngine.UIElements.PointerType.mouse)
                    BoardPointed?.Invoke(Share(board, pointer.position));
            });
            board.RegisterCallback<PointerLeaveEvent>(pointer =>
            {
                // A finger leaves whenever it is lifted, which must not take the aim away.
                if (pointer.pointerType == UnityEngine.UIElements.PointerType.mouse)
                    BoardLeft?.Invoke();
            });
            board.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.button == 1)
                    Dismissed?.Invoke();
                else
                    BoardPressed?.Invoke(Share(board, pointer.position),
                        pointer.pointerType != UnityEngine.UIElements.PointerType.mouse);
            });
            SafeAreaFitter.Fit(layer, gaps =>
            {
                BottomGapShare = gaps.BottomShare;
                HandView.SetSideGap(gaps.Side);
            });
        }

        public HandView HandView { get; }
        public HeroPanelView HeroPanelView { get; }
        public TurnPanelView TurnPanelView { get; }
        public TurnStripView TurnStripView { get; }
        public DetailsPanelView DetailsPanelView { get; }
        public LeaveFightView LeaveFightView { get; }

        public EncounterMenuView EncounterMenuView { get; }
        public AimPanelView AimPanelView { get; }
        public CardDragView CardDragView { get; }

        internal VisualElement Layer { get; }

        /// <summary>How far the bottom panels are raised for the safe area, as a share of the screen's height.</summary>
        public float BottomGapShare { get; private set; }

        /// <summary>Makes the view of the marks drawn while aiming, over the board of this view.</summary>
        public AimMarksView CreateAimMarksView(CombatView combatView) => new AimMarksView(Layer, combatView);

        /// <summary>A point of the panel as a share of it, from its top left corner.</summary>
        public Vector2 ShareOf(Vector2 panelPosition) => Share(layer.Q("board-pointer"), panelPosition);

        public event Action<Vector2> BoardPointed;
        public event Action BoardLeft;

        /// <summary>The second value is whether it was a finger or a pen, which confirm with a second press.</summary>
        public event Action<Vector2, bool> BoardPressed;

        /// <summary>A right click, which closes what is open.</summary>
        public event Action Dismissed;

        /// <summary>Asks about leaving, over everything else on the screen.</summary>
        public void ShowLeaveQuestion()
        {
            layer.BringToFront();
            LeaveFightView.Ask();
        }

        /// <summary>Puts this view over everything else on the screen, for its menu.</summary>
        public void BringToFront() => layer.BringToFront();

        private static Vector2 Share(VisualElement board, Vector2 panelPosition)
        {
            var local = board.WorldToLocal(panelPosition);
            return new Vector2(local.x / board.layout.width, local.y / board.layout.height);
        }
    }
}
