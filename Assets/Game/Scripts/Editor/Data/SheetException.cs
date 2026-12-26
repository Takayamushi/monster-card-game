using System;
using System.Collections.Generic;

namespace Game.Data.Editor
{
    public class SheetException : Exception
    {
        public IReadOnlyList<string> Problems { get; }

        public SheetException(IReadOnlyList<string> problems)
            : base("Nothing was changed. Problems in the balancing sheet:\n" + string.Join("\n", problems))
        {
            Problems = problems;
        }
    }
}
