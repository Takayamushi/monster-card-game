using System.Collections;
using Game.Combat.Controller;
using Game.Combat.View;
using Game.Tests.SafeArea;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Game.Combat.PlayTests
{
    /// <summary>A fight on a phone: the panels stay in the safe area and the board moves up with the hand.</summary>
    public class CombatSafeAreaTests
    {
        private const float TestSpeed = 1000f;
        private const float TimeLimitSeconds = 60f;
        private const float ScreenMargin = 24f;
        private const float GlyphInset = 64f;
        private const float GlyphWidth = 44f;

        private CombatSceneController combatSceneController;
        private CombatHudController combatHudController;
        private BoardViewSettings boardViewSettings;
        private float speedBefore;

        private CombatView CombatView => combatSceneController.CombatView;
        private VisualElement Root => CombatView.UiDocument.rootVisualElement;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            SafeAreaTestScreen.UseIPhone();
            yield return SceneManager.LoadSceneAsync("Combat", LoadSceneMode.Single);
            yield return null;
            combatSceneController = Object.FindFirstObjectByType<CombatSceneController>();
            combatHudController = Object.FindFirstObjectByType<CombatHudController>();
            boardViewSettings = CombatView.BoardCamera.BoardViewSettings;
            speedBefore = boardViewSettings.playbackSpeed;
            boardViewSettings.playbackSpeed = TestSpeed;
            Assert.That(combatHudController.TryPerform(new PlaceHeroAction(new Vector2Int(4, 1))), Is.True);
            var deadline = Time.realtimeSinceStartup + TimeLimitSeconds;
            while (combatHudController.IsPlayingTurns && Time.realtimeSinceStartup < deadline)
                yield return null;
            yield return SafeAreaTestScreen.Settle();
        }

        [TearDown]
        public void Restore()
        {
            boardViewSettings.playbackSpeed = speedBefore;
            SafeAreaTestScreen.UseDevice();
        }

        [UnityTest]
        public IEnumerator PanelsStayInTheSafeArea()
        {
            var card = combatSceneController.Encounter.CardsOf(CombatSide.Player).Piles.Hand[0];
            combatHudController.PressCard(card.CardNumber);
            yield return SafeAreaTestScreen.Settle();

            foreach (var elementName in new[]
                         { "hero-panel", "turn-panel", "hand", "details", "round", "encounter-menu-button" })
                SafeAreaTestScreen.AssertInside(Root.Q(elementName));
        }

        [UnityTest]
        public IEnumerator TheCoversStillReachTheEdges()
        {
            combatHudController.CombatHudView.ShowLeaveQuestion();
            yield return SafeAreaTestScreen.Settle();

            SafeAreaTestScreen.AssertCoversScreen(Root.Q("leave-question"));
        }

        [UnityTest]
        public IEnumerator TheMenuAndSettingsOverAFightAreSafe()
        {
            var encounterMenuController = Object.FindFirstObjectByType<EncounterMenuController>();
            encounterMenuController.Open();
            yield return SafeAreaTestScreen.Settle();
            SafeAreaTestScreen.AssertCoversScreen(Root.Q("encounter-menu"));
            SafeAreaTestScreen.AssertInside(Root.Q("encounter-menu-back"));
        }

        [UnityTest]
        public IEnumerator TheBoardMovesUpWithTheHand()
        {
            var camera = CombatView.BoardCamera.Camera;
            var share = SafeAreaTestScreen.GapsOn(Root).BottomShare;
            var raisedHeight = camera.WorldToViewportPoint(Vector3.zero).y;
            Assert.That(share, Is.GreaterThan(0f));

            SafeAreaTestScreen.UseComputer();
            yield return SafeAreaTestScreen.Settle();

            Assert.That(raisedHeight - camera.WorldToViewportPoint(Vector3.zero).y,
                Is.EqualTo(share).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator OnAComputerThePanelsKeepTheirOwnMargins()
        {
            SafeAreaTestScreen.UseComputer();
            yield return SafeAreaTestScreen.Settle();

            var heroPanel = Root.Q("hero-panel");
            var rounding = SafeAreaTestScreen.PixelRounding(heroPanel);
            Assert.That(heroPanel.worldBound.xMin, Is.EqualTo(ScreenMargin).Within(rounding));
            Assert.That(SafeAreaTestScreen.PanelSize(heroPanel).y - heroPanel.worldBound.yMax,
                Is.EqualTo(ScreenMargin).Within(rounding));
        }

        [UnityTest]
        public IEnumerator TheButtonsOfAScrollingHandMoveInOnAPhoneOnly()
        {
            var hand = Root.Q("hand");
            // Narrow enough that even a few cards scroll.
            hand.style.width = 400f;
            yield return SafeAreaTestScreen.Settle();
            var previousGlyph = Root.Q("hand-glyph-previous");
            var nextGlyph = Root.Q("hand-glyph-next");
            Assert.That(previousGlyph.style.left.value.value, Is.EqualTo(GlyphInset));
            Assert.That(nextGlyph.style.left.value.value,
                Is.EqualTo(hand.layout.width - GlyphWidth - GlyphInset).Within(0.5f));

            SafeAreaTestScreen.UseComputer();
            yield return SafeAreaTestScreen.Settle();

            Assert.That(previousGlyph.style.left.value.value, Is.Zero);
        }
    }
}
