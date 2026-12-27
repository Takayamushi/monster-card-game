using System;

namespace Game.Data.Editor
{
    /// <summary>A row of the Effects tab matched to its class.</summary>
    public class EffectInSheet
    {
        public string Id;
        public Type Type;
        public SheetEffectAttribute Numbers;
    }
}
