using System.Collections.Generic;
using Game.Cards;
using Game.Data;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>Everything about the open card or piece, top left.</summary>
    public class DetailsPanelView
    {
        private const string HiddenClass = "details__hidden";
        private const float WideAspect = 1.7f;
        private const float MiddleAspect = 1.55f;

        private readonly VisualElement details;
        private readonly VisualElement panel;
        private readonly Label costLabel;
        private readonly Label nameLabel;
        private readonly Label sideLabel;
        private readonly CardIcon artIcon;
        private readonly VisualElement kindRow;
        private readonly CardIcon kindIcon;
        private readonly Label kindLabel;
        private readonly VisualElement rules;
        private readonly VisualElement stats;
        private readonly VisualElement holding;
        private readonly VisualElement holdingList;
        private readonly VisualElement reason;
        private readonly Label reasonLabel;

        internal DetailsPanelView(VisualElement root)
        {
            details = root.Q("details");
            panel = details.Q("details-panel");
            costLabel = details.Q<Label>("details-cost");
            nameLabel = details.Q<Label>("details-name");
            sideLabel = details.Q<Label>("details-side");
            artIcon = details.Q<CardIcon>("details-art-icon");
            kindRow = details.Q("details-kind-row");
            kindIcon = details.Q<CardIcon>("details-kind-icon");
            kindLabel = details.Q<Label>("details-kind");
            rules = details.Q("details-rules");
            stats = details.Q("details-stats");
            holding = details.Q("details-holding");
            holdingList = details.Q("details-holding-list");
            reason = details.Q("details-reason");
            reasonLabel = reason.Q<Label>();
            root.RegisterCallback<GeometryChangedEvent>(geometry => FitArt(geometry.newRect.width,
                geometry.newRect.height));
        }

        public bool IsShown => !details.ClassListContains(HiddenClass);
        public string NameText => nameLabel.text;

        /// <summary>Empty when there is no line under the panel.</summary>
        public string ReasonText => reason.ClassListContains(HiddenClass) ? "" : reasonLabel.text;

        internal void Hide() => details.AddToClassList(HiddenClass);

        /// <summary>A card from hand, with why it cannot be played when mana is not the reason.</summary>
        internal void ShowCard(HandCardState handCardState, string unplayableReason)
        {
            var card = handCardState.Card.Card;
            Open(card.displayName, card);
            costLabel.text = handCardState.Card.ManaCost.ToString();
            costLabel.parent.RemoveFromClassList(HiddenClass);
            panel.RemoveFromClassList("details__panel--piece");
            sideLabel.AddToClassList(HiddenClass);
            holding.AddToClassList(HiddenClass);
            panel.EnableInClassList("details__panel--playable", handCardState.IsPlayable);
            panel.EnableInClassList("details__panel--unplayable", !handCardState.IsPlayable);
            panel.EnableInClassList("details__panel--lacks-mana", handCardState.LacksMana);

            if (card is MonsterCard monsterCard)
            {
                ShowMonsterRules(monsterCard);
                AddStat("Health", monsterCard.Health.ToString());
                AddStat("Attack", monsterCard.AttackDamage.ToString());
                AddStat("Move", monsterCard.MoveDistance.ToString());
                AddStat("Range", monsterCard.AttackRange.ToString());
                AddStat("Speed", monsterCard.Speed.ToString());
            }
            else
            {
                AddRule(null, card.BuildDescription());
            }

            reason.EnableInClassList(HiddenClass, string.IsNullOrEmpty(unplayableReason));
            reasonLabel.text = unplayableReason;
        }

        /// <summary>A piece on the grid, with what it holds.</summary>
        internal void ShowPiece(Piece piece)
        {
            var monsterPiece = piece as MonsterPiece;
            Open(PieceName.Of(piece), monsterPiece?.MonsterCard);
            costLabel.parent.AddToClassList(HiddenClass);
            panel.AddToClassList("details__panel--piece");
            sideLabel.RemoveFromClassList(HiddenClass);
            sideLabel.text = piece.Side == CombatSide.Player ? "Yours" : "Enemy";
            sideLabel.EnableInClassList("details__side--enemy", piece.Side == CombatSide.Enemy);
            panel.RemoveFromClassList("details__panel--playable");
            panel.RemoveFromClassList("details__panel--unplayable");
            panel.RemoveFromClassList("details__panel--lacks-mana");
            reason.AddToClassList(HiddenClass);

            if (monsterPiece != null)
                ShowMonsterRules(monsterPiece.MonsterCard);
            AddStat("Health", piece.LostHealth > 0
                ? $"{piece.Health}/{piece.MaximumHealth}"
                : piece.Health.ToString());
            AddStat("Attack", WithChange(piece.AttackDamage, piece.AttackDamageChange));
            AddStat("Move", WithChange(piece.MoveDistance, piece.MoveDistanceChange));
            AddStat("Range", WithChange(piece.AttackRange, piece.AttackRangeChange));
            if (monsterPiece != null)
                AddStat("Speed", monsterPiece.Speed.ToString());

            holding.RemoveFromClassList(HiddenClass);
            if (piece.Equipment.Count == 0)
                holdingList.Add(Text("Nothing", "details__nothing"));
            foreach (var equipmentCard in piece.Equipment)
                AddHeld(equipmentCard);
        }

        private static string WithChange(int value, int change) =>
            change == 0 ? value.ToString() : $"{value} {(change > 0 ? "\u2191" : "\u2193")}";

        /// <summary>Clears the panel and fills the name, art and kind line. A null card is a hero.</summary>
        private void Open(string displayName, CardDefinition card)
        {
            details.RemoveFromClassList(HiddenClass);
            nameLabel.text = displayName;
            rules.Clear();
            stats.Clear();
            holdingList.Clear();

            kindIcon.EnableInClassList(HiddenClass, card == null);
            CardTypeLook.Colour(panel, card);
            if (card == null)
            {
                artIcon.Shape = CardIconShape.Circle;
                kindLabel.text = "Cardmancer";
                return;
            }

            artIcon.Shape = CardTypeLook.ShapeOf(card);
            kindIcon.Shape = CardTypeLook.ShapeOf(card);
            var kinds = new List<string> { CardTypeLook.NameOf(card) };
            if (card is MonsterCard monsterCard)
            {
                if (monsterCard.behaviour != null)
                    kinds.Add(monsterCard.behaviour.displayName);
                if (monsterCard.keyword != null)
                    kinds.Add(monsterCard.keyword.displayName);
            }

            kindLabel.text = string.Join(" \u00B7 ", kinds);
        }

        private void ShowMonsterRules(MonsterCard monsterCard)
        {
            if (monsterCard.behaviour != null)
                AddRule(monsterCard.behaviour.displayName, monsterCard.behaviour.description);
            if (monsterCard.keyword != null)
                AddRule(monsterCard.keyword.displayName, monsterCard.keyword.description);
            foreach (var cardAbility in monsterCard.creatureAbilities)
                AddRule(null, cardAbility.description);
        }

        private void AddRule(string ruleName, string ruleText)
        {
            if (string.IsNullOrEmpty(ruleText))
                return;
            var rule = new VisualElement();
            rule.AddToClassList("details__rule");
            if (ruleName != null)
                rule.Add(Text(ruleName, "details__rule-name"));
            rule.Add(Text(ruleText.EndsWith(".") ? ruleText : ruleText + ".", "details__rule-text"));
            rules.Add(rule);
        }

        private void AddStat(string statName, string statValue)
        {
            var cell = new VisualElement();
            cell.AddToClassList("details__stat");
            cell.Add(Text(statValue, "details__stat-value"));
            cell.Add(Text(statName, "details__stat-name"));
            stats.Add(cell);
        }

        private void AddHeld(CardInstance equipmentCard)
        {
            var row = new VisualElement();
            row.AddToClassList("details__held");
            row.Add(Text(equipmentCard.Card.displayName, "details__held-name"));
            row.Add(Text(equipmentCard.Card.BuildDescription(), "details__held-text"));
            holdingList.Add(row);
        }

        private static Label Text(string text, string className)
        {
            var label = new Label(text);
            label.AddToClassList(className);
            return label;
        }

        /// <summary>The art gives up room on narrower screens, so that no square is covered.</summary>
        private void FitArt(float width, float height)
        {
            if (height <= 0f)
                return;
            var aspect = width / height;
            details.EnableInClassList("details--small-art", aspect < WideAspect && aspect >= MiddleAspect);
            details.EnableInClassList("details--no-art", aspect < MiddleAspect);
        }
    }
}
