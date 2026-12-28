using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>
    /// Draws what the player's monsters will do: the marks on the board, the arrows and expected amounts over it, and
    /// the selected monster's plan on the right. It only reads the fight.
    /// </summary>
    [DefaultExecutionOrder(101)] // After the camera and the badges, so that the marks follow the board.
    public class MonsterPreviewView : MonoBehaviour
    {
        private const string HiddenClass = "monster-preview--hidden";
        private const string FadedClass = "monster-preview__mark--faded";
        private const float MarkHeight = 1.9f;
        private const float TargetHeight = 1f;
        private const float ArrowStartDistance = 0.62f;
        private const float ArrowEndDistance = 0.6f;
        private const float ArrowLift = 0.75f;
        private const float LongArrowLift = 1.5f;
        private const float LongArrowLength = 3f;
        private const int ArrowPointCount = 25;
        private static readonly Vector2 AmountOffset = new Vector2(56f, -6f);
        private const float OutcomeOffset = 58f;
        private const float TagOffset = 22f;
        private const float OrderSideOffset = 64f;
        private const float OrderBelowOffset = 12f;

        [SerializeField] private CombatView combatView;
        [SerializeField] private VisualTreeAsset previewTemplate;

        /// <summary>One entry for each element over the board, with how to find its place.</summary>
        private readonly List<Action> placements = new List<Action>();

        private VisualElement layer;
        private VisualElement marks;
        private VisualElement plan;
        private MonsterPreviewGroundView groundView;
        private Vector2Int gridSize;

        /// <summary>What is on screen now. Empty when the preview is hidden.</summary>
        public MonsterPreviewPicture Picture { get; private set; } = new MonsterPreviewPicture();

        /// <summary>Set by the scene builder.</summary>
        public void Connect(CombatView view, VisualTreeAsset template)
        {
            combatView = view;
            previewTemplate = template;
        }

        public void Show(Encounter encounter, int selectedPieceNumber = 0)
        {
            Hide();
            CreateLayer();
            gridSize = new Vector2Int(encounter.Grid.Width, encounter.Grid.Height);
            Picture = MonsterPreviewReader.Read(encounter, selectedPieceNumber);
            groundView = new MonsterPreviewGroundView(combatView.BoardCamera.BoardViewSettings, gridSize);
            groundView.Show(transform, Picture, encounter);

            foreach (var arrowMark in Picture.ArrowMarks)
                AddArrow(arrowMark);
            foreach (var walkMark in Picture.WalkMarks)
                AddOrder(walkMark);
            foreach (var amountMark in Picture.AmountMarks)
                AddAmount(amountMark);
            foreach (var tagMark in Picture.TagMarks)
                AddTag(tagMark);
            ShowPlan(Picture.PlanDescription);
            layer.RemoveFromClassList(HiddenClass);
        }

        public void Hide()
        {
            Picture = new MonsterPreviewPicture();
            placements.Clear();
            marks?.Clear();
            layer?.AddToClassList(HiddenClass);
            groundView?.Dispose();
            groundView = null;
        }

        private void LateUpdate()
        {
            // The layer has no size until the panel has laid it out.
            if (layer == null || float.IsNaN(layer.layout.width))
                return;
            foreach (var placement in placements)
                placement();
        }

        private void OnDestroy() => Hide();

        private void CreateLayer()
        {
            if (layer != null)
                return;
            layer = previewTemplate.Instantiate();
            layer.AddToClassList("monster-preview-layer");
            layer.pickingMode = PickingMode.Ignore;
            marks = layer.Q("marks");
            plan = layer.Q("plan");
            // Above the health badges, and below the rest of the interface.
            var root = combatView.UiDocument.rootVisualElement;
            root.Insert(Mathf.Min(1, root.childCount), layer);
        }

        private void AddArrow(MonsterArrowMark arrowMark)
        {
            var arrow = new MonsterPreviewArrowShape();
            arrow.AddToClassList("monster-preview__arrow");
            arrow.EnableInClassList("monster-preview__arrow--selected", arrowMark.IsSelected);
            AddMark(arrow, arrowMark.IsFaded);

            var from = Centre(arrowMark.From);
            var to = Centre(arrowMark.To);
            var length = Vector3.Distance(from, to);
            if (length <= ArrowStartDistance + ArrowEndDistance)
                return;
            var firstShare = ArrowStartDistance / length;
            var lastShare = 1f - ArrowEndDistance / length;
            var lift = length > LongArrowLength ? LongArrowLift : ArrowLift;
            var panelPoints = new Vector2[ArrowPointCount];
            placements.Add(() =>
            {
                for (var index = 0; index < ArrowPointCount; index++)
                {
                    var share = Mathf.Lerp(firstShare, lastShare, index / (ArrowPointCount - 1f));
                    var height = TargetHeight * share + lift * 4f * share * (1f - share);
                    panelPoints[index] = PanelPoint(Vector3.Lerp(from, to, share) + Vector3.up * height);
                }

                arrow.Draw(panelPoints, arrowMark.MonsterActType == MonsterActType.Heal);
            });
        }

        private void AddOrder(MonsterWalkMark walkMark)
        {
            if (!walkMark.Arrives)
                return;
            var order = new Label(MonsterPreviewText.Ordinal(walkMark.TurnNumber));
            order.AddToClassList("monster-preview__order");
            AddMark(order, walkMark.IsFaded);

            var end = Centre(walkMark.Path[walkMark.Path.Count - 1]);
            if (walkMark.Path.Count == 1)
                Place(order, () => PanelPoint(BaseEdge(end)) + new Vector2(-OrderSideOffset, 0f));
            else if (walkMark.IsSelected)
                // The ghost stands in the ring, so the number moves below it.
                Place(order, () => PanelPoint(BaseEdge(end)) + new Vector2(0f, OrderBelowOffset));
            else
                Place(order, () => PanelPoint(end));
        }

        private void AddAmount(MonsterAmountMark amountMark)
        {
            var amount = new VisualElement();
            amount.AddToClassList("monster-preview__amount");
            amount.EnableInClassList("monster-preview__amount--heal", amountMark.IsHeal);
            var shape = new MonsterPreviewMarkShape();
            shape.AddToClassList("monster-preview__amount-shape");
            amount.Add(shape);
            var number = new Label((amountMark.IsHeal ? "+" : "\u2212") + amountMark.Amount);
            number.AddToClassList("monster-preview__amount-number");
            amount.Add(number);
            AddMark(amount, amountMark.IsFaded);

            var above = Centre(amountMark.Square) + Vector3.up * MarkHeight;
            Place(amount, () => PanelPoint(above) + AmountOffset);

            if (amountMark.MonsterPreviewOutcome == MonsterPreviewOutcome.None)
                return;
            var outcome = Word(MonsterPreviewText.Outcome(amountMark.MonsterPreviewOutcome));
            AddMark(outcome, amountMark.IsFaded);
            Place(outcome, () => PanelPoint(above) + AmountOffset + new Vector2(0f, -OutcomeOffset));
        }

        private void AddTag(MonsterTagMark tagMark)
        {
            var tag = Word(MonsterPreviewText.Tag(tagMark.MonsterPreviewTagType));
            AddMark(tag, tagMark.IsFaded);
            var above = Centre(tagMark.Square) + Vector3.up * MarkHeight;
            Place(tag, () => PanelPoint(above) + new Vector2(0f, -TagOffset));
        }

        /// <summary>A word in a dashed box.</summary>
        private static VisualElement Word(string text)
        {
            var word = new VisualElement();
            word.AddToClassList("monster-preview__word");
            var shape = new MonsterPreviewMarkShape();
            shape.AddToClassList("monster-preview__word-shape");
            word.Add(shape);
            var label = new Label(text);
            label.AddToClassList("monster-preview__word-text");
            word.Add(label);
            return word;
        }

        private void ShowPlan(MonsterPlanDescription planDescription)
        {
            plan.EnableInClassList("monster-preview__plan--hidden", planDescription == null);
            if (planDescription == null)
                return;
            plan.Q<Label>("title").text = planDescription.Title;
            var steps = plan.Q("steps");
            steps.Clear();
            foreach (var step in planDescription.Steps)
            {
                var label = new Label(step);
                label.AddToClassList("monster-preview__plan-step");
                steps.Add(label);
            }

            plan.Q<Label>("reason").text = planDescription.Reason;
        }

        private void AddMark(VisualElement mark, bool isFaded)
        {
            mark.pickingMode = PickingMode.Ignore;
            mark.Query().ForEach(element => element.pickingMode = PickingMode.Ignore);
            mark.EnableInClassList(FadedClass, isFaded);
            marks.Add(mark);
        }

        private void Place(VisualElement mark, Func<Vector2> findPoint) => placements.Add(() =>
        {
            var point = findPoint();
            mark.style.left = point.x;
            mark.style.top = point.y;
        });

        private Vector3 Centre(Vector2Int square) => BoardLayout.SquareCentre(square, gridSize.x, gridSize.y);

        /// <summary>The edge of a base that is nearest the camera.</summary>
        private Vector3 BaseEdge(Vector3 centre)
        {
            var towardsViewer =
                -Vector3.ProjectOnPlane(combatView.BoardCamera.transform.forward, Vector3.up).normalized;
            return centre + towardsViewer * PlainShapeBuilder.BaseRadius;
        }

        private Vector2 PanelPoint(Vector3 position)
        {
            var viewportPoint = combatView.BoardCamera.Camera.WorldToViewportPoint(position);
            return new Vector2(viewportPoint.x * layer.layout.width,
                (1f - viewportPoint.y) * layer.layout.height);
        }
    }
}
