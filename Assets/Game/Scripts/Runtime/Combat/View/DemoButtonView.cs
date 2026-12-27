using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.View
{
    /// <summary>The button in the bottom right corner that plays and stops the demo fight.</summary>
    public class DemoButtonView
    {
        private const string LayerClass = "demo-button-layer";

        private readonly Button button;
        private readonly DemoButtonIcon icon;

        public DemoButtonView(VisualElement root, VisualTreeAsset demoButtonTemplate)
        {
            var layer = demoButtonTemplate.Instantiate();
            layer.AddToClassList(LayerClass);
            layer.pickingMode = PickingMode.Ignore;
            button = layer.Q<Button>("demo-button");
            icon = button.Q<DemoButtonIcon>();
            root.Add(layer);

            button.clicked += () => Pressed?.Invoke();
            // Enter and a gamepad's south button already press a focused button. Space does not.
            button.RegisterCallback<KeyDownEvent>(keyDown =>
            {
                if (keyDown.keyCode == KeyCode.Space)
                    Pressed?.Invoke();
            });
            Show(DemoButtonState.Play);
            button.schedule.Execute(button.Focus);
        }

        public event Action Pressed;

        public DemoButtonState DemoButtonState { get; private set; }

        public void Show(DemoButtonState demoButtonState)
        {
            DemoButtonState = demoButtonState;
            icon.Show(demoButtonState);
            button.EnableInClassList("demo-button--play", demoButtonState == DemoButtonState.Play);
            button.EnableInClassList("demo-button--stop", demoButtonState == DemoButtonState.Stop);
            button.EnableInClassList("demo-button--play-again", demoButtonState == DemoButtonState.PlayAgain);
        }
    }
}
