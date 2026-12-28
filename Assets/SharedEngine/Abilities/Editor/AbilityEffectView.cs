using System;
using SharedEngine.Stats;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>One effect of an ability, edited in place. A missing effect can only be removed.</summary>
    internal sealed class AbilityEffectView
    {
        private const string HiddenClass = "ability-hidden";
        private const string ViewDataPrefix = "ability-effect-";

        private readonly AbilityEffect abilityEffect;
        private readonly Foldout foldout;
        private readonly VisualElement body;
        private readonly VisualElement durationField;

        public VisualElement Root { get; } = new VisualElement();

        public event Action RemoveRequested;
        public event Action Changed;

        public AbilityEffectView(VisualTreeAsset effectLayout, VisualTreeAsset modifierLayout,
            AbilityEffect shownEffect, AbilityFieldMarks fieldMarks)
        {
            abilityEffect = shownEffect;
            effectLayout.CloneTree(Root);
            Root.AddToClassList("ability-effect");
            foldout = Root.Q<Foldout>("effect");
            body = Root.Q("effect-body");
            durationField = Root.Q("duration");
            foldout.RegisterValueChangedCallback(_ => ShowBody());
            Root.Q<Button>("remove").clicked += () => RemoveRequested?.Invoke();

            var showButton = Root.Q<Button>("show");
            if (abilityEffect == null)
            {
                foldout.text = "Missing effect";
                foldout.SetValueWithoutNotify(false);
                body.AddToClassList(HiddenClass);
                showButton.AddToClassList(HiddenClass);
                return;
            }

            foldout.text = abilityEffect.name;
            // Unity remembers which effects were open under this key.
            foldout.viewDataKey = ViewDataPrefix +
                                  AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(abilityEffect));
            // The remembered state comes back without a change event, after the view is on screen.
            foldout.schedule.Execute(ShowBody);
            showButton.clicked += () =>
            {
                Selection.activeObject = abilityEffect;
                EditorGUIUtility.PingObject(abilityEffect);
            };

            var serializedEffect = new SerializedObject(abilityEffect);
            Root.TrackSerializedObjectValue(serializedEffect, _ => Changed?.Invoke());
            Root.Q<EnumField>("duration-type").BindProperty(
                serializedEffect.FindProperty(nameof(AbilityEffect.durationType)));
            Root.Q<FloatField>("duration").BindProperty(
                serializedEffect.FindProperty(nameof(AbilityEffect.duration)));
            fieldMarks.Add(abilityEffect, nameof(AbilityEffect.duration), durationField);

            BuildModifiers(modifierLayout, serializedEffect, fieldMarks);
            AbilityExtraFields.AddTo(Root.Q("effect-more-fields"), serializedEffect,
                nameof(AbilityEffect.durationType), nameof(AbilityEffect.duration), nameof(AbilityEffect.modifiers));
        }

        public void Open()
        {
            foldout.value = true;
            ShowBody();
        }

        /// <summary>Shows the duration only for timed effects, and how many abilities share the effect.</summary>
        public void Update(AbilityAssetIndex abilityAssetIndex)
        {
            if (abilityEffect == null) return;

            ShowBody();
            durationField.EnableInClassList(HiddenClass,
                abilityEffect.durationType != AbilityEffectDurationType.Timed);
            int useCount = abilityAssetIndex.CountUses(abilityEffect);
            Root.Q<Label>("used-by").text = useCount > 1
                ? $"Used by {useCount} abilities. A change here changes all of them."
                : "Used only here";
        }

        private void ShowBody() => body.EnableInClassList(HiddenClass, !foldout.value);

        private void BuildModifiers(VisualTreeAsset modifierLayout, SerializedObject serializedEffect,
            AbilityFieldMarks fieldMarks)
        {
            VisualElement modifiers = Root.Q("modifiers");
            SerializedProperty modifiersProperty = serializedEffect.FindProperty(nameof(AbilityEffect.modifiers));
            for (int modifierIndex = 0; modifierIndex < modifiersProperty.arraySize; modifierIndex++)
            {
                SerializedProperty modifierProperty = modifiersProperty.GetArrayElementAtIndex(modifierIndex);
                SerializedProperty statProperty =
                    modifierProperty.FindPropertyRelative(nameof(AbilityEffectModifier.statDefinition));
                var row = new VisualElement();
                modifierLayout.CloneTree(row);
                modifiers.Add(row);

                var statField = row.Q<ObjectField>("stat");
                statField.objectType = typeof(StatDefinition);
                statField.BindProperty(statProperty);
                fieldMarks.Add(abilityEffect, statProperty.propertyPath, statField);
                row.Q<EnumField>("operation").BindProperty(
                    modifierProperty.FindPropertyRelative(nameof(AbilityEffectModifier.operation)));
                row.Q<FloatField>("amount").BindProperty(
                    modifierProperty.FindPropertyRelative(nameof(AbilityEffectModifier.amount)));

                int removedIndex = modifierIndex;
                row.Q<Button>("remove").clicked += () =>
                {
                    AbilityArrayEdits.Remove(serializedEffect, nameof(AbilityEffect.modifiers), removedIndex);
                    Changed?.Invoke();
                };
            }
            Root.Q<Button>("add-modifier").clicked += () =>
            {
                AbilityArrayEdits.Add(serializedEffect, nameof(AbilityEffect.modifiers));
                Changed?.Invoke();
            };
        }
    }
}
