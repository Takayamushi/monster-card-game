using System;
using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Combat;
using Game.Data;
using Game.Interface.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.EncounterPicker.View
{
    /// <summary>The list of Encounters on the left, and the details, monster limit and Start on the right.</summary>
    public class EncounterPickerView
    {
        private const string LayerClass = "encounter-picker-layer";
        private const string PickedClass = "encounter-entry__ring--picked";
        private const string ChosenClass = "encounter-picker__limit--chosen";
        private const string HiddenClass = "encounter-picker--hidden";
        private const string HintedBackClass = "encounter-picker__back--hinted";

        /// <summary>How far the mouse moves before a press on the list drags it instead of picking.</summary>
        private const float DragThreshold = 8f;

        /// <summary>The room kept between the board and the panels.</summary>
        private const float BoardMargin = 12f;

        private readonly VisualElement layer;
        private readonly VisualTreeAsset entryTemplate;
        private readonly VisualTreeAsset enemyTemplate;
        private readonly VisualElement listPanel;
        private readonly VisualElement detailsPanel;
        private readonly VisualElement backButton;
        private readonly ScrollView list;
        private readonly ScrollView details;
        private readonly VisualElement enemies;
        private readonly List<VisualElement> entries = new List<VisualElement>();
        private readonly Dictionary<MonsterLimitChoice, VisualElement> limitButtons;

        private readonly InputHint lowerLimitHint;
        private readonly InputHint higherLimitHint;
        private readonly InputHint backHint;
        private readonly InputHint startHint;

        private bool isPressed;
        private bool isDragging;
        private float pressPosition;
        private float pressOffset;

        public EncounterPickerView(VisualElement root, VisualTreeAsset screenTemplate, VisualTreeAsset entryTemplate,
            VisualTreeAsset enemyTemplate)
        {
            this.entryTemplate = entryTemplate;
            this.enemyTemplate = enemyTemplate;
            layer = screenTemplate.Instantiate();
            layer.AddToClassList(LayerClass);
            layer.pickingMode = PickingMode.Ignore;
            root.Add(layer);

            listPanel = layer.Q("list-panel");
            detailsPanel = layer.Q("details-panel");
            backButton = layer.Q("back");
            backButton.RegisterCallback<ClickEvent>(click => BackPressed?.Invoke());
            list = layer.Q<ScrollView>("encounters");
            details = layer.Q<ScrollView>("details");
            enemies = layer.Q("enemies");
            limitButtons = new Dictionary<MonsterLimitChoice, VisualElement>
            {
                { MonsterLimitChoice.Usual, layer.Q("limit-usual") },
                { MonsterLimitChoice.Fewest, layer.Q("limit-fewest") },
                { MonsterLimitChoice.Most, layer.Q("limit-most") }
            };

            foreach (var limitButton in limitButtons)
            {
                var monsterLimitChoice = limitButton.Key;
                limitButton.Value.RegisterCallback<ClickEvent>(click => LimitPressed?.Invoke(monsterLimitChoice));
            }

            lowerLimitHint = layer.Q<InputHint>("hint-lower-limit");
            higherLimitHint = layer.Q<InputHint>("hint-higher-limit");
            backHint = layer.Q<InputHint>("hint-back");
            startHint = layer.Q<InputHint>("hint-start");

            layer.Q("start").RegisterCallback<ClickEvent>(click => StartPressed?.Invoke());
            listPanel.RegisterCallback<GeometryChangedEvent>(changed => ReportBoardArea());
            detailsPanel.RegisterCallback<GeometryChangedEvent>(changed => ReportBoardArea());
            DragListWithMouse();
            SafeAreaFitter.Fit(layer);
        }

        /// <summary>An entry of the list was used, counted from 0.</summary>
        public event Action<int> EntryPressed;

        public event Action<MonsterLimitChoice> LimitPressed;
        public event Action StartPressed;
        public event Action BackPressed;

        /// <summary>
        /// The part of the screen left for the board changed: its left and right edge as shares of the width.
        /// </summary>
        public event Action<float, float> BoardAreaChanged;

        public bool IsBackShown => !backButton.ClassListContains(HiddenClass);
        public int EntryCount => entries.Count;
        public string PickedName => layer.Q<Label>("name").text;

        public IReadOnlyList<string> EnemyNames =>
            enemies.Query<Label>("enemy-name").ToList().Select(label => label.text).ToList();

        public string LimitText(MonsterLimitChoice monsterLimitChoice) =>
            limitButtons[monsterLimitChoice].Q<Label>().text;

        public void SetBackShown(bool isShown) => backButton.EnableInClassList(HiddenClass, !isShown);

        /// <summary>The button names on screen: Back, the two limit buttons and Start.</summary>
        public IReadOnlyList<string> ShownHints => layer.Query<InputHint>().ToList()
            .Select(inputHint => inputHint.ButtonName)
            .Where(buttonName => buttonName.Length > 0)
            .ToList();

        /// <summary>Puts each button name by what it does. A null name shows nothing.</summary>
        public void ShowHints(string lowerLimit, string higherLimit, string back, string start)
        {
            lowerLimitHint.ButtonName = lowerLimit;
            higherLimitHint.ButtonName = higherLimit;
            backHint.ButtonName = back;
            backButton.EnableInClassList(HintedBackClass, !string.IsNullOrEmpty(back));
            startHint.ButtonName = start;
        }

        public void ShowList(IReadOnlyList<EncounterDefinition> encounterDefinitions)
        {
            list.Clear();
            entries.Clear();
            for (var index = 0; index < encounterDefinitions.Count; index++)
            {
                var entry = entryTemplate.Instantiate();
                entry.Q<Label>("entry-name").text = encounterDefinitions[index].displayName;
                entry.Q<Label>("entry-summary").text = EncounterPickerText.Summary(encounterDefinitions[index]);
                var entryIndex = index;
                entry.Q("entry").RegisterCallback<ClickEvent>(click => EntryPressed?.Invoke(entryIndex));
                list.Add(entry);
                entries.Add(entry);
            }
        }

        /// <summary>Marks an entry and writes its details. The enemies are read from the preview of the fight.</summary>
        public void ShowPicked(int entryIndex, EncounterDefinition encounterDefinition, Encounter preview)
        {
            for (var index = 0; index < entries.Count; index++)
                entries[index].Q("entry-ring").EnableInClassList(PickedClass, index == entryIndex);
            // After the layout, so that the first one shown is scrolled to as well.
            var picked = entries[entryIndex];
            list.schedule.Execute(() => list.ScrollTo(picked));

            var encounterType = encounterDefinition.encounterType;
            layer.Q<Label>("name").text = encounterDefinition.displayName;
            layer.Q<Label>("kind").text = EncounterPickerText.Kind(encounterType);
            layer.Q<Label>("goal").text = EncounterPickerText.Goal(encounterType);
            layer.Q<Label>("enemies-title").text = EncounterPickerText.EnemiesTitle(encounterType);
            layer.Q<Label>("limit-note").text = EncounterPickerText.LimitNote(encounterType);
            details.scrollOffset = Vector2.zero;

            enemies.Clear();
            var enemyHero = preview.FindHero(CombatSide.Enemy);
            if (enemyHero != null)
                AddEnemy(encounterDefinition.displayName,
                    EncounterPickerText.HeroKind(DeckList.Of(encounterDefinition.enemyDeck).Cards.Count),
                    enemyHero.Health, enemyHero.AttackDamage);

            foreach (var monsters in preview.Pieces.OfType<MonsterPiece>().GroupBy(piece => piece.MonsterCard))
            {
                var monster = monsters.First();
                AddEnemy(EncounterPickerText.MonsterName(monsters.Key, monsters.Count()),
                    EncounterPickerText.MonsterKind(monsters.Key), monster.Health, monster.AttackDamage);
            }
        }

        public void ShowLimit(MonsterLimitChoice chosen, int usual, int fewest, int most)
        {
            ShowLimitButton(MonsterLimitChoice.Usual, EncounterPickerText.UsualLimit(usual), chosen);
            ShowLimitButton(MonsterLimitChoice.Fewest, fewest.ToString(), chosen);
            ShowLimitButton(MonsterLimitChoice.Most, most.ToString(), chosen);
        }

        private void ShowLimitButton(MonsterLimitChoice monsterLimitChoice, string text, MonsterLimitChoice chosen)
        {
            var limitButton = limitButtons[monsterLimitChoice];
            var isChosen = monsterLimitChoice == chosen;
            limitButton.EnableInClassList(ChosenClass, isChosen);
            limitButton.Q<Label>().text = EncounterPickerText.Limit(text, isChosen);
        }

        private void AddEnemy(string enemyName, string enemyKind, int health, int attackDamage)
        {
            var row = enemyTemplate.Instantiate();
            row.Q<Label>("enemy-name").text = enemyName;
            row.Q<Label>("enemy-kind").text = enemyKind;
            row.Q<Label>("enemy-health").text = health.ToString();
            row.Q<Label>("enemy-attack").text = attackDamage.ToString();
            enemies.Add(row);
        }

        private void ReportBoardArea()
        {
            var width = layer.layout.width;
            if (!(width > 0f) || !(detailsPanel.layout.width > 0f))
                return;
            BoardAreaChanged?.Invoke((listPanel.layout.xMax + BoardMargin) / width,
                (detailsPanel.layout.xMin - BoardMargin) / width);
        }

        /// <summary>A scroll view can be dragged by touch already; this adds the mouse.</summary>
        private void DragListWithMouse()
        {
            list.RegisterCallback<PointerDownEvent>(pointer =>
            {
                if (pointer.pointerType != UnityEngine.UIElements.PointerType.mouse || pointer.button != 0)
                    return;
                isPressed = true;
                pressPosition = pointer.position.y;
                pressOffset = list.scrollOffset.y;
            }, TrickleDown.TrickleDown);
            list.RegisterCallback<PointerMoveEvent>(pointer =>
            {
                if (!isPressed)
                    return;
                if ((pointer.pressedButtons & 1) == 0)
                {
                    isPressed = false;
                    return;
                }

                var moved = pointer.position.y - pressPosition;
                if (!isDragging && Mathf.Abs(moved) < DragThreshold)
                    return;
                // Taking the pointer keeps the entry under it from being picked on release.
                isDragging = true;
                list.CapturePointer(pointer.pointerId);
                list.scrollOffset = new Vector2(0f, pressOffset - moved);
            }, TrickleDown.TrickleDown);
            list.RegisterCallback<PointerUpEvent>(pointer =>
            {
                if (isDragging)
                    list.ReleasePointer(pointer.pointerId);
                isPressed = false;
                isDragging = false;
            }, TrickleDown.TrickleDown);
        }
    }
}
