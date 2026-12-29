using System;
using System.IO;
using Game.Data;
using UnityEngine;

namespace Game.Cards
{
    /// <summary>Writes and reads one deck file in the save folder.</summary>
    public class DeckStore
    {
        private const string TemporaryExtension = ".tmp";

        private readonly string fileName;

        public DeckStore(string deckFileName)
        {
            fileName = deckFileName;
        }

        public string FilePath => Path.Combine(SaveFolder.Location, fileName);

        public bool HasFile => File.Exists(FilePath);

        /// <summary>The deck in the file, or null when it cannot be read.</summary>
        public DeckFile Read()
        {
            try
            {
                var deckFile = JsonUtility.FromJson<DeckFile>(File.ReadAllText(FilePath));
                if (deckFile?.version == DeckFile.CurrentVersion && deckFile.cards != null
                    && deckFile.startingHand != null)
                    return deckFile;
                Debug.LogWarning($"{FilePath} holds no deck this version of the game can read.");
                return null;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException
                                              || exception is ArgumentException)
            {
                Debug.LogWarning($"{FilePath} could not be read: {exception.Message}");
                return null;
            }
        }

        /// <summary>
        /// Writes to a temporary file first and swaps it in, so that a crash cannot leave half a deck. When it fails,
        /// the old file stays and the Console says so.
        /// </summary>
        public bool Write(DeckFile deckFile)
        {
            var temporaryPath = FilePath + TemporaryExtension;
            try
            {
                Directory.CreateDirectory(SaveFolder.Location);
                File.WriteAllText(temporaryPath, JsonUtility.ToJson(deckFile, true));
                if (HasFile)
                    File.Replace(temporaryPath, FilePath, null);
                else
                    File.Move(temporaryPath, FilePath);
                return true;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"The deck could not be saved to {FilePath}: {exception.Message}");
                return false;
            }
        }

        public void Delete() => File.Delete(FilePath);
    }
}
