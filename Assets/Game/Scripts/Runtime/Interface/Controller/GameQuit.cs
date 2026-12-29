using UnityEngine;

namespace Game.Interface.Controller
{
    /// <summary>Closes the game, or stops Play mode in Unity.</summary>
    public static class GameQuit
    {
        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
