using System.Collections;
using Game.Combat.View;
using Game.Tests.SafeArea;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Game.EncounterPicker.PlayTests
{
    /// <summary>The picker on a phone: both panels in the safe area and the board between them.</summary>
    public class EncounterPickerSafeAreaTests
    {
        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            SafeAreaTestScreen.UseIPhone();
            yield return SceneManager.LoadSceneAsync("EncounterPicker", LoadSceneMode.Single);
            yield return SafeAreaTestScreen.Settle();
        }

        [TearDown]
        public void Restore() => SafeAreaTestScreen.UseDevice();

        [UnityTest]
        public IEnumerator ThePanelsAreInTheSafeAreaAndTheBoardIsBetweenThem()
        {
            var combatView = Object.FindFirstObjectByType<CombatView>();
            var root = combatView.UiDocument.rootVisualElement;
            var listPanel = root.Q("list-panel");
            var detailsPanel = root.Q("details-panel");

            SafeAreaTestScreen.AssertInside(listPanel);
            SafeAreaTestScreen.AssertInside(detailsPanel);
            var width = SafeAreaTestScreen.PanelSize(root).x;
            foreach (var pieceView in combatView.PieceViews)
                Assert.That(combatView.BoardCamera.Camera.WorldToViewportPoint(pieceView.transform.position).x * width,
                    Is.InRange(listPanel.worldBound.xMax, detailsPanel.worldBound.xMin));
            yield break;
        }
    }
}
