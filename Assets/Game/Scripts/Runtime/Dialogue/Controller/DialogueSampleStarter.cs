using UnityEngine;
using SharedEngine.SimpleDialogueSystem;

namespace Game.Dialogue.Controller
{
    /// <summary>
    /// Shows a sample dialogue, to try the screen by hand. Press Play, select the object and pick the action from the
    /// component's menu.
    /// </summary>
    public class DialogueSampleStarter : MonoBehaviour
    {
        [SerializeField] private SharedEngine.SimpleDialogueSystem.Dialogue sampleDialogue;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(SharedEngine.SimpleDialogueSystem.Dialogue dialogue) => sampleDialogue = dialogue;

        [ContextMenu("Show the sample dialogue")]
        private void ShowSampleDialogue()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("Press Play before showing the sample dialogue.", this);
                return;
            }

            if (!DialogueSystem.Show(sampleDialogue, () => Debug.Log("The dialogue was read to its end.", this)))
                Debug.Log("A dialogue is already showing.", this);
        }
    }
}
