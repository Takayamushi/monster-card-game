using System;

namespace Game.Data
{
    /// <summary>The row of the Effects tab that a kind of effect belongs to, and which numbers it takes.</summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class SheetEffectAttribute : Attribute
    {
        public readonly string Id;
        public bool UsesAmount = true;
        public int MinimumAmount = 1;
        public bool UsesDuration;

        public SheetEffectAttribute(string id) => Id = id;
    }
}
