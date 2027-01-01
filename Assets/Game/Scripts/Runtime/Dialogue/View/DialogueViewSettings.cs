using UnityEngine;

namespace Game.Dialogue.View
{
    /// <summary>How fast dialogue appears and is skipped. Edit the asset in the Inspector.</summary>
    public class DialogueViewSettings : ScriptableObject
    {
        [Tooltip("Seconds for each letter to appear. 0 shows a line at once")]
        [Min(0f)] public float secondsPerLetter = 0.03f;

        [Tooltip("How long the input is held before skipping starts")]
        [Min(0f)] public float holdSeconds = 0.5f;

        [Tooltip("How long each line stays while skipping")]
        [Min(0.01f)] public float secondsPerSkippedLine = 0.2f;

        [Tooltip("How long the wheel stays empty, so that a short press shows nothing")]
        [Min(0f)] public float emptyWheelSeconds = 0.15f;
    }
}
