using System;

namespace Game.Data
{
    /// <summary>The name a script has in the Card Editor, and which numbers a card gives it.</summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class CardScriptAttribute : Attribute
    {
        public readonly string ScriptName;

        /// <summary>An effect of this script names a stat, how it changes and for how long.</summary>
        public bool ChangesStats;

        public bool UsesAmount;
        public bool UsesDuration;

        public CardScriptAttribute(string scriptName) => ScriptName = scriptName;
    }
}
