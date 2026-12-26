using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;

namespace Game.Data.Editor
{
    /// <summary>Reads the cell values of an .xlsx file: tab name, row number, column letters.</summary>
    public static class XlsxReader
    {
        private static readonly XNamespace Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private static readonly XNamespace Relations = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        public static Dictionary<string, SortedDictionary<int, Dictionary<string, string>>> Read(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var archive = new ZipArchive(stream, ZipArchiveMode.Read);

            var shared = archive.GetEntry("xl/sharedStrings.xml") == null
                ? new List<string>()
                : Load(archive, "xl/sharedStrings.xml").Root.Elements(Main + "si").Select(Text).ToList();
            var targets = Load(archive, "xl/_rels/workbook.xml.rels").Root.Elements()
                .ToDictionary(relation => (string)relation.Attribute("Id"), relation => (string)relation.Attribute("Target"));

            var tabs = new Dictionary<string, SortedDictionary<int, Dictionary<string, string>>>();
            foreach (var sheet in Load(archive, "xl/workbook.xml").Root.Element(Main + "sheets").Elements(Main + "sheet"))
            {
                var target = targets[(string)sheet.Attribute(Relations + "id")].TrimStart('/');
                if (!target.StartsWith("xl/", StringComparison.Ordinal))
                {
                    target = "xl/" + target;
                }

                var rows = new SortedDictionary<int, Dictionary<string, string>>();
                foreach (var row in Load(archive, target).Descendants(Main + "row"))
                {
                    var cells = new Dictionary<string, string>();
                    foreach (var cell in row.Elements(Main + "c"))
                    {
                        var value = Value(cell, shared);
                        if (!string.IsNullOrEmpty(value))
                        {
                            var column = new string(((string)cell.Attribute("r")).TakeWhile(char.IsLetter).ToArray());
                            cells[column] = value;
                        }
                    }

                    rows[int.Parse((string)row.Attribute("r"), CultureInfo.InvariantCulture)] = cells;
                }

                tabs[(string)sheet.Attribute("name")] = rows;
            }

            return tabs;
        }

        private static XDocument Load(ZipArchive archive, string name)
        {
            var entry = archive.GetEntry(name) ?? throw new InvalidDataException($"The file has no {name}");
            using var stream = entry.Open();
            return XDocument.Load(stream);
        }

        private static string Text(XElement element) => string.Concat(element.Descendants(Main + "t").Select(t => t.Value));

        private static string Value(XElement cell, List<string> shared)
        {
            var kind = (string)cell.Attribute("t");
            if (kind == "inlineStr")
            {
                return Text(cell).Trim();
            }

            var value = cell.Element(Main + "v")?.Value;
            if (value != null && kind == "s")
            {
                return shared[int.Parse(value, CultureInfo.InvariantCulture)].Trim();
            }

            return value?.Trim();
        }
    }
}
