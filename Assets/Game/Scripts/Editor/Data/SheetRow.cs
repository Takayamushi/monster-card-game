using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>One row of a tab, read by header text. Records what is wrong with it.</summary>
    public class SheetRow
    {
        private readonly List<string> problems;
        private readonly string tab;
        private readonly int number;
        private readonly Dictionary<string, string> values;

        public string Id = "";
        public string Name = "";

        public SheetRow(List<string> problems, string tab, int number, Dictionary<string, string> values)
        {
            this.problems = problems;
            this.tab = tab;
            this.number = number;
            this.values = values;
        }

        public void Problem(string message)
        {
            var label = values.TryGetValue("ID", out var id) ? id : "no ID";
            problems.Add($"{tab} row {number} ({label}): {message}");
        }

        public bool Has(string column) => values.ContainsKey(column);

        public string Text(string column, bool required = true)
        {
            if (values.TryGetValue(column, out var value))
            {
                return value;
            }

            if (required)
            {
                Problem($"'{column}' is empty");
            }

            return "";
        }

        public float Decimal(string column, bool required = true, float minimum = 0)
        {
            var text = Text(column, required);
            if (text == "")
            {
                return 0;
            }

            if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            {
                Problem($"'{column}' must be a number, not '{text}'");
                return 0;
            }

            if (value < minimum)
            {
                Problem($"'{column}' must be at least {minimum}, not {text}");
            }

            return value;
        }

        public int Whole(string column, bool required = true, int minimum = 0)
        {
            var value = Decimal(column, required, minimum);
            if (value != Mathf.Floor(value))
            {
                Problem($"'{column}' must be a whole number");
            }

            return (int)value;
        }

        /// <summary>Looks up a name. Returns null when empty or unknown.</summary>
        public string Reference(string column, Dictionary<string, string> byName, string what, bool required = true)
        {
            var name = Text(column, required);
            if (name == "")
            {
                return null;
            }

            if (byName.TryGetValue(name, out var id))
            {
                return id;
            }

            Problem($"unknown {what} '{name}'");
            return null;
        }

        public SheetEntry<T> Entry<T>(Action<T, AssetLinks> apply) where T : ScriptableObject, ISheetAsset =>
            new() { Id = Id, Name = Name, Apply = apply };
    }
}
