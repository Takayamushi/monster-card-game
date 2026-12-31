using System.Collections;
using System.Linq;
using Game.Combat.View;
using Game.MainMenu.Controller;
using Game.MainMenu.View;
using Game.Tests.SafeArea;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Game.MainMenu.PlayTests
{
    /// <summary>The main menu, deck builder and Settings on a phone.</summary>
    public class MainMenuSafeAreaTests
    {
        private MainMenuController mainMenuController;
        private CombatView combatView;

        private VisualElement Root => combatView.UiDocument.rootVisualElement;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            SafeAreaTestScreen.UseIPhone();
            yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);
            yield return null;
            mainMenuController = Object.FindFirstObjectByType<MainMenuController>();
            combatView = Object.FindFirstObjectByType<CombatView>();
            mainMenuController.HasQuit = true;
            yield return SafeAreaTestScreen.Settle();
        }

        [TearDown]
        public void Restore() => SafeAreaTestScreen.UseDevice();

        [UnityTest]
        public IEnumerator TheButtonsAreInTheSafeAreaAndTheBoardIsBesideThem()
        {
            foreach (var elementName in new[] { "encounters", "deck-builder", "settings", "quit" })
                SafeAreaTestScreen.AssertInside(Root.Q(elementName));

            var size = SafeAreaTestScreen.PanelSize(Root);
            var rightEdge = size.x - SafeAreaTestScreen.GapsOn(Root).Side;
            foreach (var pieceView in combatView.PieceViews)
                Assert.That(combatView.BoardCamera.Camera.WorldToViewportPoint(pieceView.transform.position).x * size.x,
                    Is.InRange(Root.Q("column").worldBound.xMax, rightEdge));
            yield break;
        }

        [UnityTest]
        public IEnumerator TheQuitQuestionStillDimsTheWholeScreen()
        {
            mainMenuController.Perform(MainMenuCommand.Back);
            yield return SafeAreaTestScreen.Settle();

            SafeAreaTestScreen.AssertCoversScreen(Root.Q("quit-question"));
        }

        [UnityTest]
        public IEnumerator SettingsKeepsBackInTheSafeArea()
        {
            mainMenuController.Press(MainMenuButton.Settings);
            yield return SafeAreaTestScreen.Settle();

            SafeAreaTestScreen.AssertCoversScreen(Root.Q(className: "overlay"));
            SafeAreaTestScreen.AssertInside(Root.Q("settings-back"));
        }

        [UnityTest]
        public IEnumerator TheDeckBuilderIsInTheSafeArea()
        {
            mainMenuController.Press(MainMenuButton.DeckBuilder);
            yield return SafeAreaTestScreen.Settle();
            var screen = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None)
                .Select(document => document.rootVisualElement?.Q(className: "deck-builder"))
                .First(element => element != null);

            SafeAreaTestScreen.AssertCoversScreen(screen);
            foreach (var elementName in new[] { "back", "tab-all", "card-preview", "deck-panel", "grid" })
                SafeAreaTestScreen.AssertInside(screen.Q(elementName));
            var grid = screen.Q("grid");
            Assert.That(SafeAreaTestScreen.PanelSize(grid).y - grid.worldBound.yMax,
                Is.EqualTo(SafeAreaTestScreen.GapsOn(grid).Bottom + 24f)
                    .Within(SafeAreaTestScreen.PixelRounding(grid)));
            mainMenuController.DeckBuilderController.Back();
        }
    }
}
