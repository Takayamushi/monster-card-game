using UnityEngine;

namespace Game.Data
{
    /// <summary>Where the game keeps the player's saved files.</summary>
    public static class SaveFolder
    {
        private static string replacement;

        /// <summary>Unity's folder for player data, unless another one took its place.</summary>
        public static string Location => replacement ?? Application.persistentDataPath;

        /// <summary>For test runs, which must not touch the player's own files.</summary>
        public static void UseInstead(string folder) => replacement = folder;

        public static void UsePlayerData() => replacement = null;
    }
}
