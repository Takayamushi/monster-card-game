using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>
    /// Rebuilds the data assets when the sheet file in the project changes, and from the Game menu.
    /// </summary>
    public class GameDataImport : AssetPostprocessor
    {
        public const string DataFolder = "Assets/Game/Data";
        public const string SheetPath = DataFolder + "/Source/balancing_sheet.xlsx";

        private static void OnPostprocessAllAssets(
            string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            // Assets cannot safely be created while an import is running.
            if (imported.Contains(SheetPath))
            {
                EditorApplication.delayCall += Rebuild;
            }
        }

        [MenuItem("Game/Rebuild game data")]
        public static void Rebuild()
        {
            try
            {
                var changes = GameDataBuilder.Build(SheetPath, DataFolder);
                Debug.Log(changes.Count == 0 ? "Game data: no changes." : "Game data:\n" + string.Join("\n", changes));
            }
            catch (SheetException error)
            {
                Debug.LogError(error.Message);
            }
        }

        [MenuItem("Game/Check game data")]
        public static void Check()
        {
            try
            {
                SheetParser.Parse(SheetPath, CardAssets.Cards(DataFolder));
                Debug.Log("Game data: the balancing sheet has no bad entries.");
            }
            catch (SheetException error)
            {
                Debug.LogError(error.Message);
            }
        }

        /// <summary>For -executeMethod. Fails the run on a bad sheet or a missing file.</summary>
        public static void RebuildFromCommandLine()
        {
            if (!File.Exists(SheetPath))
            {
                throw new FileNotFoundException(SheetPath);
            }

            Debug.Log("Game data:\n" + string.Join("\n", GameDataBuilder.Build(SheetPath, DataFolder)));
        }
    }
}
