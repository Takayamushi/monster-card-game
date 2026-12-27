using System.Collections;
using Game.Combat.View;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Combat.Controller
{
    /// <summary>
    /// Plays a short fight on the shown line-up when the demo button is pressed, so that the playback can be watched
    /// before the controls exist.
    /// </summary>
    public class CombatDemoController : MonoBehaviour
    {
        [SerializeField] private CombatSceneController combatSceneController;
        [SerializeField] private VisualTreeAsset demoButtonTemplate;

        public DemoButtonView DemoButtonView { get; private set; }

        /// <summary>Set by the scene builder.</summary>
        public void Connect(CombatSceneController sceneController, VisualTreeAsset template)
        {
            combatSceneController = sceneController;
            demoButtonTemplate = template;
        }

        /// <summary>What the button does: starts the demo, or stops it and puts the starting board back.</summary>
        public void PressDemoButton()
        {
            if (DemoButtonView.DemoButtonState == DemoButtonState.Stop)
            {
                StopAllCoroutines();
                combatSceneController.StartLineUp(combatSceneController.ShownLineUp);
                DemoButtonView.Show(DemoButtonState.Play);
                return;
            }

            DemoButtonView.Show(DemoButtonState.Stop);
            StartCoroutine(PlayDemo());
        }

        private void Start()
        {
            DemoButtonView = new DemoButtonView(combatSceneController.CombatView.UiDocument.rootVisualElement,
                demoButtonTemplate);
            DemoButtonView.Pressed += PressDemoButton;
        }

        private IEnumerator PlayDemo()
        {
            var demoFight = new DemoFight();
            combatSceneController.StartLineUp(combatSceneController.ShownLineUp, demoFight.PlayerDeck);
            var encounter = combatSceneController.Encounter;

            for (var combatAction = demoFight.NextAction(encounter); combatAction != null;
                 combatAction = demoFight.NextAction(encounter))
            {
                var actionReport = encounter.PerformAction(combatAction);
                yield return combatSceneController.CombatView.Play(encounter, actionReport.CombatResults);
            }

            DemoButtonView.Show(DemoButtonState.PlayAgain);
        }
    }
}
