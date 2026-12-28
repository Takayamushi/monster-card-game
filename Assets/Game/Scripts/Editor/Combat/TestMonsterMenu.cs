using System.Linq;
using Game.Combat.Controller;
using Game.Data;
using UnityEditor;
using UnityEngine;

namespace Game.Combat.Editor
{
    /// <summary>
    /// A menu item for trying things out until cards can be played on the board: plays a monster card from your hand,
    /// by the normal rules, on the allowed square nearest an opponent. Remove it once T-23 is built.
    /// </summary>
    public static class TestMonsterMenu
    {
        private const string MenuPath = "Game/Place a test monster";

        [MenuItem(MenuPath)]
        public static void Place()
        {
            var combatSceneController = Object.FindFirstObjectByType<CombatSceneController>();
            var combatHudController = Object.FindFirstObjectByType<CombatHudController>();
            if (combatSceneController == null || combatHudController == null)
            {
                Explain("Open the Combat scene and press Play first.");
                return;
            }

            var encounter = combatSceneController.Encounter;
            var hero = encounter.FindHero(CombatSide.Player);
            var opponents = encounter.Pieces.Where(piece => piece.Side != CombatSide.Player).ToList();
            var squares = Enumerable.Range(1, encounter.Grid.Width)
                .SelectMany(column => Enumerable.Range(1, encounter.Grid.Height)
                    .Select(row => new Vector2Int(column, row)))
                .OrderBy(square => opponents.Count == 0
                    ? 0
                    : opponents.Min(opponent => CombatGrid.Distance(square, opponent.Square)))
                .ToList();
            var placed = hero != null && encounter.CardsOf(CombatSide.Player).Piles.Hand
                .Where(card => card.Card is MonsterCard)
                .SelectMany(card => squares.Select(square =>
                    new PlayMonsterAction(hero.PieceNumber, card.CardNumber, square)))
                .Any(combatHudController.TryPerform);
            if (!placed)
                Explain("No monster can be placed now. It has to be your turn, with a monster card in your hand, "
                        + "enough mana and room on the board. In the first round, press End turn once to get more "
                        + "mana.");
        }

        [MenuItem(MenuPath, true)]
        private static bool CanPlace() => Application.isPlaying;

        private static void Explain(string message) =>
            EditorUtility.DisplayDialog("Place a test monster", message, "OK");
    }
}
