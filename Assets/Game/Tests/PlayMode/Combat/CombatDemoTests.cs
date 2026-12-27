using System.Collections;
using System.Linq;
using Game.Combat.Controller;
using Game.Combat.View;
using Game.Data;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Combat.PlayTests
{
    /// <summary>The demo fight plays out on screen and ends with the picture matching the fight.</summary>
    public class CombatDemoTests
    {
        private const float TestSpeed = 1000f;
        private const float TimeLimitSeconds = 60f;

        private CombatSceneController combatSceneController;
        private CombatDemoController combatDemoController;
        private BoardViewSettings boardViewSettings;
        private float speedBefore;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Combat", LoadSceneMode.Single);
            yield return null;
            combatSceneController = Object.FindFirstObjectByType<CombatSceneController>();
            combatDemoController = Object.FindFirstObjectByType<CombatDemoController>();
            boardViewSettings = combatSceneController.CombatView.BoardCamera.BoardViewSettings;
            speedBefore = boardViewSettings.playbackSpeed;
            boardViewSettings.playbackSpeed = TestSpeed;
        }

        [TearDown]
        public void RestoreSpeed() => boardViewSettings.playbackSpeed = speedBefore;

        [UnityTest]
        public IEnumerator TheScreenMatchesTheFightAfterTheDemoOfEachLineUp()
        {
            var combatView = combatSceneController.CombatView;
            foreach (var lineUp in GameDatabase.Load().encounters)
            {
                combatSceneController.StartLineUp(lineUp);
                combatDemoController.PressDemoButton();
                var deadline = Time.realtimeSinceStartup + TimeLimitSeconds;
                while (combatDemoController.DemoButtonView.DemoButtonState == DemoButtonState.Stop
                       && Time.realtimeSinceStartup < deadline)
                    yield return null;

                Assert.That(combatDemoController.DemoButtonView.DemoButtonState,
                    Is.EqualTo(DemoButtonState.PlayAgain), lineUp.id);
                var encounter = combatSceneController.Encounter;
                Assert.That(combatView.PieceViews.Count, Is.EqualTo(encounter.Pieces.Count), lineUp.id);
                Assert.That(combatView.PieceBadgeViews.Count, Is.EqualTo(encounter.Pieces.Count), lineUp.id);
                Assert.That(combatView.EffectLabelViews, Is.Empty, lineUp.id);
                foreach (var piece in encounter.Pieces)
                {
                    var pieceView = combatView.PieceViews.Single(view => view.PieceNumber == piece.PieceNumber);
                    var badgeView = combatView.PieceBadgeViews.Single(view => view.PieceView == pieceView);
                    var centre = BoardLayout.SquareCentre(piece.Square, encounter.Grid.Width, encounter.Grid.Height);
                    Assert.That(Vector3.Distance(pieceView.transform.position, centre), Is.LessThan(0.001f),
                        lineUp.id);
                    Assert.That(badgeView.HealthText, Is.EqualTo(piece.Health.ToString()), lineUp.id);
                }
            }
        }

        [UnityTest]
        public IEnumerator StopPutsTheStartingBoardBack()
        {
            var piecesAtStart = combatSceneController.Encounter.Pieces.Count;
            combatDemoController.PressDemoButton();
            for (var frame = 0; frame < 20; frame++)
                yield return null;
            combatDemoController.PressDemoButton();
            yield return null;

            Assert.That(combatDemoController.DemoButtonView.DemoButtonState, Is.EqualTo(DemoButtonState.Play));
            Assert.That(combatSceneController.Encounter.Pieces.Count, Is.EqualTo(piecesAtStart));
            Assert.That(combatSceneController.CombatView.PieceViews.Count, Is.EqualTo(piecesAtStart));
            Assert.That(combatSceneController.CombatView.EffectLabelViews, Is.Empty);
        }

        [Test]
        public void TheRuntimeMultiplierScalesTheSettingsSpeed()
        {
            var combatView = combatSceneController.CombatView;
            boardViewSettings.playbackSpeed = 1f;
            Assert.That(combatView.ActualPlaybackSpeed, Is.EqualTo(1f));

            combatView.RuntimeSpeedMultiplier = 3f;

            Assert.That(combatView.ActualPlaybackSpeed, Is.EqualTo(3f));
            Assert.That(boardViewSettings.playbackSpeed, Is.EqualTo(1f));
        }

        /// <summary>Unity validates the UI Document when its object is selected in the editor.</summary>
        [UnityTest]
        public IEnumerator ValidatingTheCombatObjectKeepsTheInterface()
        {
            var combatView = combatSceneController.CombatView;
            var rootVisualElement = combatView.UiDocument.rootVisualElement;
            var elementCount = rootVisualElement.childCount;

            combatView.UiDocument.SendMessage("OnValidate");
            yield return null;

            Assert.That(combatView.UiDocument.rootVisualElement, Is.SameAs(rootVisualElement));
            Assert.That(rootVisualElement.childCount, Is.EqualTo(elementCount));
            Assert.That(rootVisualElement.panel, Is.Not.Null);
        }

        [Test]
        public void TheDemoShowsMovesAttacksAndDefeats()
        {
            var demoFight = new DemoFight();
            combatSceneController.StartLineUp(combatSceneController.ShownLineUp, demoFight.PlayerDeck);
            var encounter = combatSceneController.Encounter;
            var combatResults = new System.Collections.Generic.List<CombatResult>();
            for (var combatAction = demoFight.NextAction(encounter); combatAction != null;
                 combatAction = demoFight.NextAction(encounter))
                combatResults.AddRange(encounter.PerformAction(combatAction).CombatResults);

            Assert.That(combatResults.OfType<PieceMovedResult>(), Is.Not.Empty);
            Assert.That(combatResults.OfType<PieceDamagedResult>(), Is.Not.Empty);
            Assert.That(combatResults.OfType<PieceDefeatedResult>(), Is.Not.Empty);
        }
    }
}
