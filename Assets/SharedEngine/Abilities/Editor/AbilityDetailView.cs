using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharedEngine.Stats;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>The sections of one ability, edited in place.</summary>
    internal sealed class AbilityDetailView
    {
        private const string HiddenClass = "ability-hidden";

        private readonly VisualElement container;
        private readonly VisualTreeAsset detailLayout;
        private readonly VisualTreeAsset costLayout;
        private readonly VisualTreeAsset problemLayout;
        private readonly VisualTreeAsset effectLayout;
        private readonly VisualTreeAsset modifierLayout;
        private readonly Func<Rect, Vector2> toScreen;
        private readonly ScriptableObject layoutOwner;
        private readonly AbilityFieldMarks fieldMarks = new AbilityFieldMarks();
        private readonly List<AbilityEffectView> effectViews = new List<AbilityEffectView>();

        private AbilityDefinition abilityDefinition;
        private AbilityAssetIndex abilityAssetIndex;
        private string shownStructure;
        private bool refreshScheduled;

        public event Action<string> RenameRequested;
        public event Action DuplicateRequested;
        public event Action DeleteRequested;

        /// <summary>A value of the shown ability, or of one of its assets, changed.</summary>
        public event Action Changed;

        public AbilityDetailView(VisualElement container, ScriptableObject layoutOwner, Func<Rect, Vector2> toScreen)
        {
            this.container = container;
            this.layoutOwner = layoutOwner;
            this.toScreen = toScreen;
            detailLayout = AbilityEditorLayouts.Load(layoutOwner, "AbilityDetailView");
            costLayout = AbilityEditorLayouts.Load(layoutOwner, "AbilityCostRow");
            problemLayout = AbilityEditorLayouts.Load(layoutOwner, "AbilityProblemRow");
            effectLayout = AbilityEditorLayouts.Load(layoutOwner, "AbilityEffectView");
            modifierLayout = AbilityEditorLayouts.Load(layoutOwner, "AbilityModifierRow");
        }

        public void Show(AbilityDefinition shownDefinition, AbilityAssetIndex index)
        {
            bool isSameDefinition = shownDefinition == abilityDefinition && container.childCount > 0;
            abilityDefinition = shownDefinition;
            abilityAssetIndex = index;
            if (isSameDefinition && shownDefinition != null) Refresh();
            else Rebuild();
        }

        /// <summary>Rebuilds when rows came or went, and otherwise only updates marks, so typing keeps its place.</summary>
        public void Refresh()
        {
            refreshScheduled = false;
            if (abilityDefinition == null)
            {
                container.Clear();
                return;
            }
            if (Structure() != shownStructure) Rebuild();
            else UpdateMarks();
        }

        // Changes are applied after the event that made them, so no element is removed while it is in use.
        private void ScheduleRefresh()
        {
            if (refreshScheduled) return;
            refreshScheduled = true;
            EditorApplication.delayCall += () =>
            {
                Refresh();
                Changed?.Invoke();
            };
        }

        private void Rebuild()
        {
            container.Clear();
            fieldMarks.Clear();
            effectViews.Clear();
            if (abilityDefinition == null) return;

            shownStructure = Structure();
            var root = new VisualElement();
            detailLayout.CloneTree(root);
            container.Add(root);

            var serializedDefinition = new SerializedObject(abilityDefinition);
            root.TrackSerializedObjectValue(serializedDefinition, _ => ScheduleRefresh());
            BuildHeader(root);
            BuildScript(root, serializedDefinition);
            BuildCostAndCooldown(root, serializedDefinition);
            BuildEffects(root, serializedDefinition);

            VisualElement moreFields = root.Q("more-fields");
            int extraFieldCount = AbilityExtraFields.AddTo(moreFields, serializedDefinition,
                nameof(AbilityDefinition.abilityScript), nameof(AbilityDefinition.abilityEffects),
                nameof(AbilityDefinition.abilityCosts), nameof(AbilityDefinition.cooldownDuration));
            root.Q("more-section").EnableInClassList(HiddenClass, extraFieldCount == 0);

            UpdateMarks();
        }

        private void BuildHeader(VisualElement root)
        {
            var nameField = root.Q<TextField>("name");
            nameField.SetValueWithoutNotify(abilityDefinition.name);
            nameField.RegisterValueChangedCallback(changeEvent =>
                RenameRequested?.Invoke(changeEvent.newValue));
            root.Q<Button>("show").clicked += () =>
            {
                Selection.activeObject = abilityDefinition;
                EditorGUIUtility.PingObject(abilityDefinition);
            };
            root.Q<Button>("duplicate").clicked += () => DuplicateRequested?.Invoke();
            root.Q<Button>("delete").clicked += () => DeleteRequested?.Invoke();
        }

        private void BuildScript(VisualElement root, SerializedObject serializedDefinition)
        {
            var scriptField = root.Q<ObjectField>("script");
            scriptField.objectType = typeof(AbilityScript);
            scriptField.BindProperty(serializedDefinition.FindProperty(nameof(AbilityDefinition.abilityScript)));
            fieldMarks.Add(abilityDefinition, nameof(AbilityDefinition.abilityScript), scriptField);

            var newButton = root.Q<Button>("new-script");
            AbilityDefinition shownDefinition = abilityDefinition;
            newButton.clicked += () => AbilityAssetDialogs.Create<AbilityScript>(newButton.worldBound,
                "Save new script", "New script", abilityScript =>
                {
                    var serializedObject = new SerializedObject(shownDefinition);
                    serializedObject.FindProperty(nameof(AbilityDefinition.abilityScript)).objectReferenceValue =
                        abilityScript;
                    serializedObject.ApplyModifiedProperties();
                    ScheduleRefresh();
                });

            if (abilityDefinition.abilityScript == null) return;
            VisualElement settings = root.Q("script-settings");
            var serializedScript = new SerializedObject(abilityDefinition.abilityScript);
            if (AbilityExtraFields.AddTo(settings, serializedScript) > 0)
                settings.TrackSerializedObjectValue(serializedScript, _ => ScheduleRefresh());
        }

        private void BuildCostAndCooldown(VisualElement root, SerializedObject serializedDefinition)
        {
            VisualElement costs = root.Q("costs");
            SerializedProperty costsProperty =
                serializedDefinition.FindProperty(nameof(AbilityDefinition.abilityCosts));
            for (int costIndex = 0; costIndex < costsProperty.arraySize; costIndex++)
            {
                SerializedProperty costProperty = costsProperty.GetArrayElementAtIndex(costIndex);
                SerializedProperty statProperty =
                    costProperty.FindPropertyRelative(nameof(AbilityCost.statDefinition));
                var row = new VisualElement();
                costLayout.CloneTree(row);
                costs.Add(row);

                var statField = row.Q<ObjectField>("stat");
                statField.objectType = typeof(StatDefinition);
                statField.BindProperty(statProperty);
                fieldMarks.Add(abilityDefinition, statProperty.propertyPath, statField);
                row.Q<FloatField>("amount")
                    .BindProperty(costProperty.FindPropertyRelative(nameof(AbilityCost.amount)));

                int removedIndex = costIndex;
                row.Q<Button>("remove").clicked += () =>
                {
                    AbilityArrayEdits.Remove(serializedDefinition, nameof(AbilityDefinition.abilityCosts),
                        removedIndex);
                    ScheduleRefresh();
                };
            }
            root.Q<Button>("add-cost").clicked += () =>
            {
                AbilityArrayEdits.Add(serializedDefinition, nameof(AbilityDefinition.abilityCosts));
                ScheduleRefresh();
            };
            root.Q<FloatField>("cooldown").BindProperty(
                serializedDefinition.FindProperty(nameof(AbilityDefinition.cooldownDuration)));
        }

        private void BuildEffects(VisualElement root, SerializedObject serializedDefinition)
        {
            VisualElement effects = root.Q("effects");
            for (int effectIndex = 0; effectIndex < abilityDefinition.abilityEffects.Length; effectIndex++)
            {
                AbilityEffect abilityEffect = abilityDefinition.abilityEffects[effectIndex];
                int removedIndex = effectIndex;
                Action remove = () =>
                {
                    AbilityArrayEdits.Remove(serializedDefinition, nameof(AbilityDefinition.abilityEffects),
                        removedIndex);
                    ScheduleRefresh();
                };

                var effectView = new AbilityEffectView(effectLayout, modifierLayout, abilityEffect, fieldMarks);
                effectView.RemoveRequested += remove;
                effectView.Changed += ScheduleRefresh;
                effects.Add(effectView.Root);
                effectViews.Add(effectView);
                if (abilityEffect == null)
                    fieldMarks.Add(abilityDefinition,
                        $"{nameof(AbilityDefinition.abilityEffects)}.Array.data[{effectIndex}]", effectView.Root);
            }

            AbilityDefinition shownDefinition = abilityDefinition;
            Action<AbilityEffect> addEffect = abilityEffect =>
            {
                var serializedObject = new SerializedObject(shownDefinition);
                AbilityArrayEdits.Add(serializedObject, nameof(AbilityDefinition.abilityEffects))
                    .objectReferenceValue = abilityEffect;
                serializedObject.ApplyModifiedProperties();
                ScheduleRefresh();
            };

            var existingButton = root.Q<Button>("add-existing");
            existingButton.clicked += () => AbilityEffectPicker.Show(
                new Rect(toScreen(existingButton.worldBound), existingButton.worldBound.size),
                AbilityAssetIndex.FindAssets<AbilityEffect>()
                    .Except(shownDefinition.abilityEffects)
                    .OrderBy(abilityEffect => abilityEffect.name, StringComparer.OrdinalIgnoreCase)
                    .ToList(),
                addEffect);

            var newButton = root.Q<Button>("new-effect");
            newButton.clicked += () =>
                AbilityAssetDialogs.Create(newButton.worldBound, "Save new effect", "New effect", addEffect);
        }

        private void UpdateMarks()
        {
            List<AbilityMistake> abilityMistakes = abilityDefinition.FindMistakes().ToList();
            foreach (AbilityEffectView effectView in effectViews)
                effectView.Update(abilityAssetIndex);
            fieldMarks.Mark(abilityMistakes);

            VisualElement problems = container.Q("problems");
            problems.EnableInClassList(HiddenClass, abilityMistakes.Count == 0);
            string noun = abilityMistakes.Count == 1 ? "problem" : "problems";
            problems.Q<Label>("problems-title").text =
                $"{abilityMistakes.Count} {noun}. The game will refuse this ability.";
            problems.Q<Image>("problems-icon").image = AbilityFieldMarks.WarningImage();

            VisualElement problemList = problems.Q("problem-list");
            problemList.Clear();
            foreach (AbilityMistake abilityMistake in abilityMistakes)
            {
                var row = new VisualElement();
                problemLayout.CloneTree(row);
                row.Q<Label>("message").text = abilityMistake.Message;
                row.Q<Button>("go-to").clicked += () => GoTo(abilityMistake);
                problemList.Add(row);
            }
        }

        private void GoTo(AbilityMistake abilityMistake)
        {
            VisualElement field = fieldMarks.Find(abilityMistake);
            if (field == null) return;

            foreach (AbilityEffectView effectView in effectViews)
                if (effectView.Root.Contains(field)) effectView.Open();
            // An opened effect has no size until the next layout.
            field.schedule.Execute(() =>
            {
                field.GetFirstAncestorOfType<ScrollView>()?.ScrollTo(field);
                field.Focus();
            });
        }

        // Everything that decides which rows are on screen.
        private string Structure()
        {
            var structure = new StringBuilder();
            structure.Append(abilityDefinition.name).Append('|')
                .Append(IdentityOf(abilityDefinition.abilityScript)).Append('|')
                .Append(abilityDefinition.abilityCosts.Length);
            foreach (AbilityEffect abilityEffect in abilityDefinition.abilityEffects)
            {
                structure.Append('|').Append(IdentityOf(abilityEffect));
                if (abilityEffect != null)
                    structure.Append(':').Append(abilityEffect.name).Append(':').Append(abilityEffect.modifiers.Length);
            }
            return structure.ToString();
        }

        private static int IdentityOf(UnityEngine.Object asset) => asset == null ? 0 : asset.GetHashCode();
    }
}
