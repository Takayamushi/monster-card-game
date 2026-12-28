using System;

namespace Game.Data
{
    /// <summary>The name a script has on the Effects tab, and which numbers a card gives it.</summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class SheetScriptAttribute : Attribute
    {
        public readonly string ScriptName;
        public bool UsesAmount;
        public bool UsesDuration;

        public SheetScriptAttribute(string scriptName) => ScriptName = scriptName;
    }
}
