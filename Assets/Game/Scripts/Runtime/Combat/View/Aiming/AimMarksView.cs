using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>
    /// Draws what the player is aiming: the targets on the board, and the walk, arrows, amounts and words of what
    /// would happen over it. It only draws the picture it is given.
    /// </summary>
    public class AimMarksView
    {
        private const float MarkHeight = 1.9f;
        private const float TargetHeight = 1f;
        private const float ArrowEndDistance = 0.6f;
        private const float ArrowLift = 0.75f;
        private const int ArrowPointCount = 25;
        private const float OutcomeOffset = 58f;
        private const float WordOffset = 22f;
        private const float WordStep = 44f;
        private static readonly Vector2 AmountOffset = new Vector2(56f, -6f);

        private readonly VisualElement layer;
        private readonly CombatView combatView;

        /// <summary>One entry for each element over the board, with how to find its place.</summary>
        private readonly List<Action> placements = new List<Action>();

        private AimGroundView aimGroundView;
        private MonsterPreviewGroundView walkGroundView;
        private Vector2Int gridSize;

        internal AimMarksView(VisualElement root, CombatView combatView)
        {
            layer = root.Q("aim-marks");
            this.combatView = combatView;
        }

        /// <summary>What is on screen now, or null.</summary>
        public AimPicture AimPicture { get; private set; }

        public void Show(Encounter encounter, AimPicture aimPicture)
        {
            var encounterGridSize = new Vector2Int(encounter.Grid.Width, encounter.Grid.Height);
            if (aimGroundView == null || encounterGridSize != gridSize)
            {
                Dispose();
                gridSize = encounterGridSize;
                var boardViewSettings = combatView.BoardCamera.BoardViewSettings;
                aimGroundView = new AimGroundView(boardViewSettings, gridSize);
                walkGroundView = new MonsterPreviewGroundView(boardViewSettings, gridSize);
            }

            placements.Clear();
            layer.Clear();
            AimPicture = aimPicture;
            aimGroundView.Show(combatView.transform, aimPicture);
            ShowWalk(aimPicture);

            foreach (var arrowMark in aimPicture.ArrowMarks)
                AddArrow(arrowMark);
            foreach (var amountMark in aimPicture.AmountMarks)
                AddAmount(amountMark);
            AddWords(aimPicture);
            Place();
        }

        public void Hide()
        {
            AimPicture = null;
            placements.Clear();
            layer.Clear();
            aimGroundView?.Clear();
            walkGroundView?.Clear();
        }

        /// <summary>Keeps the marks over their squares. Call it every frame, after the camera has moved.</summary>
        public void Place()
        {
            // The layer has no size until the panel has laid it out.
            if (float.IsNaN(layer.layout.width))
                return;
            foreach (var placement in placements)
                placement();
        }

        public void Dispose()
        {
            aimGroundView?.Dispose();
            walkGroundView?.Dispose();
            aimGroundView = null;
            walkGroundView = null;
        }

        private void ShowWalk(AimPicture aimPicture)
        {
            var monsterPreviewPicture = new MonsterPreviewPicture();
            if (aimPicture.WalkPath.Count > 1)
                monsterPreviewPicture.walkMarks.Add(new MonsterWalkMark(0, aimPicture.WalkPath, 0, true));
            walkGroundView.Show(combatView.transform, monsterPreviewPicture);
        }

        private void AddArrow(AimArrowMark arrowMark)
        {
            var arrow = new MonsterPreviewArrowShape();
            arrow.AddToClassList("monster-preview__arrow");
            AddMark(arrow);

            var from = Centre(arrowMark.From);
            var to = Centre(arrowMark.To);
            var length = Vector3.Distance(from, to);
            if (length <= ArrowEndDistance * 2f)
                return;
            var firstShare = ArrowEndDistance / length;
            var lastShare = 1f - firstShare;
            var panelPoints = new Vector2[ArrowPointCount];
            placements.Add(() =>
            {
                for (var index = 0; index < ArrowPointCount; index++)
                {
                    var share = Mathf.Lerp(firstShare, lastShare, index / (ArrowPointCount - 1f));
                    var height = TargetHeight + ArrowLift * 4f * share * (1f - share);
                    panelPoints[index] = PanelPoint(Vector3.Lerp(from, to, share) + Vector3.up * height);
                }

                arrow.Draw(panelPoints, false);
            });
        }

        private void AddAmount(AimAmountMark amountMark)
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
            AddMark(amount);

            var above = Centre(amountMark.Square) + Vector3.up * MarkHeight;
            Place(amount, () => PanelPoint(above) + AmountOffset);

            if (!amountMark.IsDefeated)
                return;
            var defeated = Word(MonsterPreviewText.Outcome(MonsterPreviewOutcome.Defeated));
            AddMark(defeated);
            Place(defeated, () => PanelPoint(above) + AmountOffset + new Vector2(0f, -OutcomeOffset));
        }

        /// <summary>Words over the same square are stacked.</summary>
        private void AddWords(AimPicture aimPicture)
        {
            var wordCounts = new Dictionary<Vector2Int, int>();
            foreach (var wordMark in aimPicture.WordMarks)
                AddWord(wordMark.Square, wordMark.Text, wordCounts);
            if (aimPicture.RefusedSquare.HasValue && !string.IsNullOrEmpty(aimPicture.RefusedWord))
                AddWord(aimPicture.RefusedSquare.Value, aimPicture.RefusedWord, wordCounts);
        }

        private void AddWord(Vector2Int square, string text, Dictionary<Vector2Int, int> wordCounts)
        {
            wordCounts.TryGetValue(square, out var wordsBelow);
            wordCounts[square] = wordsBelow + 1;
            var word = Word(text);
            AddMark(word);
            var above = Centre(square) + Vector3.up * MarkHeight;
            Place(word, () => PanelPoint(above) + new Vector2(0f, -WordOffset - wordsBelow * WordStep));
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

        private void AddMark(VisualElement mark)
        {
            mark.pickingMode = PickingMode.Ignore;
            mark.Query().ForEach(element => element.pickingMode = PickingMode.Ignore);
            layer.Add(mark);
        }

        private void Place(VisualElement mark, Func<Vector2> findPoint) => placements.Add(() =>
        {
            var point = findPoint();
            mark.style.left = point.x;
            mark.style.top = point.y;
        });

        private Vector3 Centre(Vector2Int square) => BoardLayout.SquareCentre(square, gridSize.x, gridSize.y);

        private Vector2 PanelPoint(Vector3 position)
        {
            var viewportPoint = combatView.BoardCamera.Camera.WorldToViewportPoint(position);
            return new Vector2(viewportPoint.x * layer.layout.width,
                (1f - viewportPoint.y) * layer.layout.height);
        }
    }
}
