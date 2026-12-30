using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Cards.Editor
{
    /// <summary>One effect on the shown card: which, its amount and turns, and its place in the order.</summary>
    public class CardEffectRowView
    {
        private const string HiddenClass = "card-editor__hidden";

        private readonly DropdownField effectField;
        private readonly IntegerField amount;
        private readonly Label amountLabel;
        private readonly IntegerField turns;
        private readonly Label turnsLabel;
        private List<CardEffectDefinition> choices = new();

        public CardEffectRowView()
        {
            Root = new VisualElement { focusable = true };
            CardEditorLayouts.CloneInto(Root, "CardEffectRow");
            effectField = Root.Q<DropdownField>("effect");
            amount = Root.Q<IntegerField>("amount");
            amountLabel = Root.Q<Label>("amount-label");
            turns = Root.Q<IntegerField>("turns");
            turnsLabel = Root.Q<Label>("turns-label");

            effectField.RegisterValueChangedCallback(change =>
            {
                var index = effectField.choices.IndexOf(change.newValue);
                if (index >= 0)
                {
                    EffectChosen?.Invoke(choices[index]);
                }
            });
            amount.RegisterValueChangedCallback(change => AmountChanged?.Invoke(change.newValue));
            turns.RegisterValueChangedCallback(change => TurnsChanged?.Invoke(change.newValue));
            Root.Q<Button>("remove").clicked += () => RemoveRequested?.Invoke();
            Root.RegisterCallback<KeyDownEvent>(keyDown =>
            {
                if (!keyDown.altKey || (keyDown.keyCode != KeyCode.UpArrow && keyDown.keyCode != KeyCode.DownArrow))
                {
                    return;
                }

                StepRequested?.Invoke(keyDown.keyCode == KeyCode.UpArrow ? -1 : 1);
                keyDown.StopPropagation();
            }, TrickleDown.TrickleDown);

            var handle = Root.Q<Label>("handle");
            handle.RegisterCallback<PointerDownEvent>(pointer => handle.CapturePointer(pointer.pointerId));
            handle.RegisterCallback<PointerUpEvent>(pointer =>
            {
                if (!handle.HasPointerCapture(pointer.pointerId))
                {
                    return;
                }

                handle.ReleasePointer(pointer.pointerId);
                Dropped?.Invoke(pointer.position.y);
            });
        }

        public event Action<CardEffectDefinition> EffectChosen;
        public event Action<int> AmountChanged;
        public event Action<int> TurnsChanged;
        public event Action RemoveRequested;

        /// <summary>One place up or down.</summary>
        public event Action<int> StepRequested;

        /// <summary>Where on screen the dragged handle was let go.</summary>
        public event Action<float> Dropped;

        public VisualElement Root { get; }

        public void Show(CardEffectEntry entry, List<CardEffectDefinition> effectChoices)
        {
            choices = effectChoices;
            effectField.choices = choices.Select(effect => effect.displayName).ToList();
            var effect = entry.effect;
            effectField.SetValueWithoutNotify(effect == null ? "Missing effect" : effect.displayName);

            var usesAmount = effect != null && effect.UsesAmount;
            var usesDuration = effect != null && effect.UsesDuration;
            amount.SetValueWithoutNotify(entry.effectAmount);
            turns.SetValueWithoutNotify(entry.durationInTurns);
            amount.EnableInClassList(HiddenClass, !usesAmount);
            amountLabel.EnableInClassList(HiddenClass, !usesAmount);
            turns.EnableInClassList(HiddenClass, !usesDuration);
            turnsLabel.EnableInClassList(HiddenClass, !usesDuration);
        }
    }
}
