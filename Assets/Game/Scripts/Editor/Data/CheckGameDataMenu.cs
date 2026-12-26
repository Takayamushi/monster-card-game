using UnityEditor;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>Game > Check game data: loads the data files and reports bad entries in the Console.</summary>
    public static class CheckGameDataMenu
    {
        [MenuItem("Game/Check game data")]
        private static void Check()
        {
            try
            {
                var data = GameDataLoader.Load();
                Debug.Log($"Game data is fine: {data.Monsters.Length} monsters, {data.Equipment.Length} equipment cards, "
                    + $"{data.Abilities.Length} ability cards, {data.Encounters.Length} encounters, {data.Settings.Length} settings.");
            }
            catch (GameDataException error)
            {
                Debug.LogError(error.Message);
            }
        }
    }
}
