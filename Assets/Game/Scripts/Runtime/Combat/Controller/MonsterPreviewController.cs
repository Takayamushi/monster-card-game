using Game.Combat.View;
using UnityEngine;

namespace Game.Combat.Controller
{
    /// <summary>
    /// Keeps the preview of the player's monsters in step with the fight and with what is open, and hides it while
    /// turns are being played.
    /// </summary>
    public class MonsterPreviewController : MonoBehaviour
    {
        [SerializeField] private CombatSceneController combatSceneController;
        [SerializeField] private CombatHudController combatHudController;
        [SerializeField] private MonsterPreviewView monsterPreviewView;

        /// <summary>The fight and the open piece that are drawn now, so that pointing about does not redraw.</summary>
        private Encounter drawnEncounter;

        private int drawnPieceNumber;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(CombatSceneController sceneController, CombatHudController hudController,
            MonsterPreviewView previewView)
        {
            combatSceneController = sceneController;
            combatHudController = hudController;
            monsterPreviewView = previewView;
        }

        // Before any Start, so that the interface's first report is heard.
        private void OnEnable() => combatHudController.SelectionShown += Refresh;

        private void OnDisable() => combatHudController.SelectionShown -= Refresh;

        private void Refresh()
        {
            if (combatHudController.IsPlayingTurns)
            {
                drawnEncounter = null;
                monsterPreviewView.Hide();
                return;
            }

            var encounter = combatSceneController.Encounter;
            var pieceNumber = combatHudController.ShownPieceNumber;
            if (encounter == drawnEncounter && pieceNumber == drawnPieceNumber)
                return;

            drawnEncounter = encounter;
            drawnPieceNumber = pieceNumber;
            monsterPreviewView.Show(encounter, pieceNumber);
        }
    }
}
