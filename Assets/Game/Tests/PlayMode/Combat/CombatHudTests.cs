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
    /// <summary>The interface shows the fight, opens what is selected and plays the turns after the player's.</summary>
    public class CombatHudTests
    {
        private const float TestSpeed = 1000f;
        private const float TimeLimitSeconds = 60f;
        private const int TurnsToEnd = 6;

        private CombatSceneController combatSceneController;
        private CombatHudController combatHudController;
        private BoardViewSettings boardViewSettings;
        private float speedBefore;

        private CombatHudView CombatHudView => combatHudController.CombatHudView;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Combat", LoadSceneMode.Single);
            yield return null;
            combatSceneController = Object.FindFirstObjectByType<CombatSceneController>();
            combatHudController = Object.FindFirstObjectByType<CombatHudController>();
            boardViewSettings = combatSceneController.CombatView.BoardCamera.BoardViewSettings;
            speedBefore = boardViewSettings.playbackSpeed;
            boardViewSettings.playbackSpeed = TestSpeed;
        }

        [TearDown]
        public void RestoreSpeed() => boardViewSettings.playbackSpeed = speedBefore;

        private IEnumerator PlaceHero()
        {
            Assert.That(combatHudController.TryPerform(new PlaceHeroAction(new Vector2Int(4, 1))), Is.True);
            yield return WaitForTurns();
        }

        private IEnumerator WaitForTurns()
        {
            var deadline = Time.realtimeSinceStartup + TimeLimitSeconds;
            while (combatHudController.IsPlayingTurns && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.That(combatHudController.IsPlayingTurns, Is.False, combatSceneController.ShownLineUp.id);
        }

        [UnityTest]
        public IEnumerator TheScreenMatchesTheFightAfterEndingTurnsOnEachLineUp()
        {
            var combatView = combatSceneController.CombatView;
            foreach (var lineUp in GameDatabase.Load().encounters)
            {
                combatSceneController.StartLineUp(lineUp);
                var encounter = combatSceneController.Encounter;
                yield return PlaceHero();
                for (var turn = 0; turn < TurnsToEnd && !encounter.IsOver; turn++)
                {
                    combatHudController.PressTurnButton();
                    yield return WaitForTurns();
                }

                Assert.That(combatView.PieceViews.Count, Is.EqualTo(encounter.Pieces.Count), lineUp.id);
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

                Assert.That(CombatHudView.TurnPanelView.ButtonText,
                    Is.EqualTo(encounter.IsOver ? "Play again" : "End turn"), lineUp.id);
            }
        }

        [UnityTest]
        public IEnumerator TheStartingScreenShowsTheHandHealthAndMana()
        {
            yield return PlaceHero();
            var encounter = combatSceneController.Encounter;
            var hero = encounter.FindHero(CombatSide.Player);
            var piles = encounter.CardsOf(CombatSide.Player).Piles;

            Assert.That(CombatHudView.HandView.HandCardViews.Count, Is.EqualTo(piles.Hand.Count));
            Assert.That(CombatHudView.HeroPanelView.HealthText,
                Is.EqualTo($"{hero.Health} / {hero.MaximumHealth}"));
            Assert.That(CombatHudView.HeroPanelView.ManaText, Is.EqualTo($"{hero.Mana} / {hero.ManaOfTurn(1)}"));
            Assert.That(CombatHudView.TurnPanelView.DeckText, Is.EqualTo(piles.Deck.Count.ToString()));
            Assert.That(CombatHudView.TurnStripView.RoundText, Is.EqualTo("Round 1"));
            Assert.That(CombatHudView.DetailsPanelView.IsShown, Is.False);
        }

        [UnityTest]
        public IEnumerator OneCardOrPieceIsOpenAtATime()
        {
            yield return PlaceHero();
            var encounter = combatSceneController.Encounter;
            var card = encounter.CardsOf(CombatSide.Player).Piles.Hand[0];
            var hero = encounter.FindHero(CombatSide.Player);
            var combatView = combatSceneController.CombatView;

            combatHudController.PressCard(card.CardNumber);
            Assert.That(CombatHudView.DetailsPanelView.NameText, Is.EqualTo(card.Card.displayName));

            combatHudController.PressSquare(hero.Square);
            Assert.That(CombatHudView.DetailsPanelView.NameText, Is.EqualTo("Your Cardmancer"));
            Assert.That(CombatHudView.HandView.HandCardViews.Any(view => view.IsSelected), Is.False);
            var badge = combatView.PieceBadgeViews.Single(view => view.PieceView.PieceNumber == hero.PieceNumber);
            Assert.That(badge.DetailText, Is.EqualTo($"/ {hero.MaximumHealth} Your Cardmancer"));

            combatHudController.PressSquare(hero.Square);
            Assert.That(CombatHudView.DetailsPanelView.IsShown, Is.False);
            Assert.That(badge.DetailText, Is.Empty);
        }

        [UnityTest]
        public IEnumerator ABadgeStaysCentredWhenItsNameIsTakenAway()
        {
            yield return PlaceHero();
            var hero = combatSceneController.Encounter.FindHero(CombatSide.Player);
            var badge = combatSceneController.CombatView.PieceBadgeViews.Single(
                view => view.PieceView.PieceNumber == hero.PieceNumber);

            combatHudController.PressSquare(hero.Square);
            yield return null;
            yield return null;
            Assert.That(badge.CentreOffset, Is.EqualTo(0f).Within(1f));

            combatHudController.PressSquare(hero.Square);
            yield return null;
            yield return null;
            Assert.That(badge.DetailText, Is.Empty);
            Assert.That(badge.CentreOffset, Is.EqualTo(0f).Within(1f));
        }

        [Test]
        public void TheRuntimeMultiplierScalesTheSettingsSpeed()
        {
            var combatView = combatSceneController.CombatView;
            // Whatever speed this computer's player has chosen.
            combatView.ChosenSpeedMultiplier = 1f;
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
    }
}
