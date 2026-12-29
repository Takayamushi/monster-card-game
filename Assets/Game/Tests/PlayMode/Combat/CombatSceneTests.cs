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
    /// <summary>The Combat scene shows every line-up in the sheet.</summary>
    public class CombatSceneTests
    {
        private CombatSceneController controller;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Combat", LoadSceneMode.Single);
            yield return null;
            controller = Object.FindFirstObjectByType<CombatSceneController>();
        }

        [UnityTest]
        public IEnumerator EachLineUpShowsOneShapePerPiece()
        {
            var lineUps = GameDatabase.Load().encounters;
            Assert.That(lineUps.Length, Is.EqualTo(8));

            foreach (var lineUp in lineUps)
            {
                controller.StartLineUp(lineUp);
                yield return null;
                var combatHudController = Object.FindFirstObjectByType<CombatHudController>();
                Assert.That(combatHudController.TryPerform(new PlaceHeroAction(new Vector2Int(4, 1))), Is.True,
                    lineUp.id);
                while (combatHudController.IsPlayingTurns)
                    yield return null;

                var pieces = controller.Encounter.Pieces;
                var combatView = controller.CombatView;
                var expectedCount = lineUp.monsters.Length + 1
                                    + (lineUp.encounterType == EncounterType.Leader ? 1 : 0);
                Assert.That(pieces.Count, Is.EqualTo(expectedCount), lineUp.id);
                Assert.That(combatView.PieceViews.Count, Is.EqualTo(expectedCount), lineUp.id);
                Assert.That(combatView.GetComponentsInChildren<PieceView>().Length, Is.EqualTo(expectedCount),
                    lineUp.id);

                foreach (var piece in pieces)
                {
                    var pieceView = combatView.PieceViews.Single(view => view.PieceNumber == piece.PieceNumber);
                    var badge = combatView.PieceBadgeViews.Single(view => view.PieceView == pieceView);
                    var centre = BoardLayout.SquareCentre(piece.Square, controller.Encounter.Grid.Width,
                        controller.Encounter.Grid.Height);
                    var baseName = piece.Side == CombatSide.Player ? "Round base" : "Spiked base";

                    Assert.That(Vector3.Distance(pieceView.transform.position, centre), Is.LessThan(0.001f),
                        lineUp.id);
                    Assert.That(pieceView.transform.Find(baseName), Is.Not.Null, lineUp.id);
                    Assert.That(badge.HealthText, Is.EqualTo(piece.Health.ToString()), lineUp.id);
                    Assert.That(badge.IsPointed, Is.EqualTo(piece.Side == CombatSide.Enemy), lineUp.id);
                    Assert.That(badge.OutlineWidth, Is.GreaterThan(0f), lineUp.id);
                    Assert.That(badge.FontName, Is.EqualTo("Inter-Bold"), lineUp.id);
                }
            }
        }

        [UnityTest]
        public IEnumerator EditingTheViewSettingsMovesTheCameraWhileRunning()
        {
            var boardCamera = controller.CombatView.BoardCamera;
            var boardViewSettings = boardCamera.BoardViewSettings;
            var pitchBefore = boardViewSettings.cameraPitch;
            try
            {
                boardViewSettings.cameraPitch = pitchBefore + 5f;
                yield return null;
                Assert.That(boardCamera.transform.eulerAngles.x, Is.EqualTo(pitchBefore + 5f).Within(0.01f));
            }
            finally
            {
                boardViewSettings.cameraPitch = pitchBefore;
            }
        }
    }
}
