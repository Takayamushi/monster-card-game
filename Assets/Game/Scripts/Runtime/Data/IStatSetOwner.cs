using System.Collections.Generic;
using SharedEngine.Stats;

namespace Game.Data
{
    /// <summary>A data asset with stat sets, which the data import saves inside it.</summary>
    public interface IStatSetOwner
    {
        /// <summary>The sets it has. An entry is null when it has none.</summary>
        IEnumerable<StatSet> StatSets { get; }
    }
}
