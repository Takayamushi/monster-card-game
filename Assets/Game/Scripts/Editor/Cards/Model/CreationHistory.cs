using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.Cards.Editor
{
    /// <summary>
    /// The cards and effects made in the window, by file GUID. It is recorded for undo, so an undo takes the
    /// latest one out of the list again, and its file is then deleted.
    /// </summary>
    public class CreationHistory : ScriptableObject
    {
        [SerializeField] private List<string> assetGuids = new();

        public IReadOnlyList<string> AssetGuids => assetGuids;

        public void Add(string assetGuid)
        {
            // Its own step, so that one undo does not also take back what was done before.
            Undo.IncrementCurrentGroup();
            Undo.RegisterCompleteObjectUndo(this, "New asset");
            assetGuids.Add(assetGuid);
        }
    }
}
