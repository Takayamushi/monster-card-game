using System.Collections.Generic;
using System.Linq;

namespace SharedEngine.PRViewer
{
    /// <summary>A bulleted list of names for a dialog. Unity cuts off long dialog texts.</summary>
    public static class DialogList
    {
        /// <summary>The longest text that a dialog shows whole.</summary>
        public const int DialogCharacters = 512;

        private const int NamesShown = 10;

        /// <summary>Lists as many names as fit in the given length, then says how many are left out.</summary>
        public static string Format(IReadOnlyList<string> names, int maximumCharacters)
        {
            for (int shown = System.Math.Min(names.Count, NamesShown); shown > 0; shown--)
            {
                string list = string.Join("\n", names.Take(shown).Select(name => $"• {name}"));
                if (shown < names.Count)
                    list += $"\n• and {names.Count - shown} more";
                if (list.Length <= maximumCharacters)
                    return list;
            }

            return names.Count == 1 ? "• 1 file" : $"• {names.Count} files";
        }
    }
}
