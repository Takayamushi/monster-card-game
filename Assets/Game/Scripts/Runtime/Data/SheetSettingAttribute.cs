using System;

namespace Game.Data
{
    /// <summary>The row of the Settings tab that fills a field.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class SheetSettingAttribute : Attribute
    {
        public readonly string Id;

        public SheetSettingAttribute(string id) => Id = id;
    }
}
