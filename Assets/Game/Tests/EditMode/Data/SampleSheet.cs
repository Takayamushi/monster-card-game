using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Text;

namespace Game.Data.Tests
{
    /// <summary>A small balancing sheet that tests can change and write as .xlsx.</summary>
    public class SampleSheet
    {
        public readonly Dictionary<string, List<object[]>> Tabs = new()
        {
            ["Behaviours"] = Rows(
                Row("Behaviour", "What the monster does", "ID"),
                Row("Hunter", "Attacks", "BEH-001")),
            ["Keywords"] = Rows(
                Row("Keyword", "What it does", "Points", "ID"),
                Row("Watchful", "Watches", 2, "KEY-002")),
            ["Items"] = Rows(
                Row("Name", "Category", "Description", "ID"),
                Row("Ash", "Magical item", "Warm ash", "ITM-001"),
                Row("Claw", "Monster part", "A claw", "ITM-002"),
                Row("Bone", "Material item", "Old bone", "ITM-003")),
            ["Monster drops"] = Rows(
                Row("Monster", "Item", "Count"),
                Row("MON-001 Hound", "Ash", 1)),
            ["Recipes"] = Rows(
                Row("Card", "Item", "Count"),
                Row("ABL-001 Snare", "Ash", 2)),
            ["Encounters"] = Rows(
                Row("Name", "Type", "Player monster limit", "Monster 1", "Square 1", "Monster 2", "Square 2",
                    "Monster 3", "Square 3", "Enemy hero health", "Enemy hero square", "Enemy deck", "Enemy AI", "ID", "Enemy hero attack",
                    "Enemy hero move", "Enemy hero range", "Enemy hero starting mana", "Enemy hero mana per turn",
                    "Enemy hero maximum mana"),
                Row("Lone", "Wild", 1, "MON-001 Hound", "D6", null, null, null, null, null, null, null, null, "ENC-001", null, null, null, null, null, null),
                Row("Rival", "Leader", 1, null, null, null, null, null, null, 10, "D2", "Raiders", "Careful", "ENC-002",
                    2, 3, 1, 2, 1, 8)),
            ["Enemy decks"] = Rows(
                Row("Name", "ID"),
                Row("Raiders", "DCK-001")),
            ["Enemy deck cards"] = Rows(
                Row("Deck", "Card", "Copies", "In starting hand"),
                Row("Raiders", "MON-001 Hound", 1, 1),
                Row("Raiders", "EQP-001 Blade", 1, 1),
                Row("Raiders", "ABL-001 Snare", 1, 1)),
            ["Enemy AI"] = Rows(
                Row("Name", "Priority 1", "Priority 2", "Priority 3", "Priority 4", "Priority 5", "Priority 6",
                    "Stops protecting itself from round", "ID"),
                Row("Careful", "Win now", null, "Attack", null, null, null, 20, "EAI-001")),
            ["Settings"] = SettingRows()
        };

        public void Set(string tab, string column, object value, int row = 1)
        {
            var index = System.Array.IndexOf(Tabs[tab][0], column);
            Tabs[tab][row][index] = value;
        }

        public void SetSetting(string id, object value) => Tabs["Settings"].Single(row => id.Equals(row[2]))[1] = value;

        public void Write(string path)
        {
            File.Delete(path);
            using var stream = new FileStream(path, FileMode.CreateNew);
            using var archive = new ZipArchive(stream, ZipArchiveMode.Create);
            var sheets = new StringBuilder();
            var relations = new StringBuilder();
            var number = 0;
            foreach (var tab in Tabs)
            {
                number++;
                sheets.Append($"<sheet name=\"{tab.Key}\" sheetId=\"{number}\" r:id=\"rId{number}\"/>");
                relations.Append($"<Relationship Id=\"rId{number}\" Target=\"worksheets/sheet{number}.xml\"/>");
                var body = string.Concat(tab.Value.Select((row, r) =>
                    $"<row r=\"{r + 1}\">" + string.Concat(row.Select((value, c) => Cell((char)('A' + c), r + 1, value))) + "</row>"));
                Add(archive, $"xl/worksheets/sheet{number}.xml",
                    $"<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData>{body}</sheetData></worksheet>");
            }

            Add(archive, "xl/workbook.xml",
                "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" "
                + $"xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets>{sheets}</sheets></workbook>");
            Add(archive, "xl/_rels/workbook.xml.rels",
                $"<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">{relations}</Relationships>");
        }

        private static string Cell(char column, int row, object value)
        {
            if (value == null)
            {
                return "";
            }

            return value is string text
                ? $"<c r=\"{column}{row}\" t=\"inlineStr\"><is><t>{SecurityElement.Escape(text)}</t></is></c>"
                : $"<c r=\"{column}{row}\"><v>{System.Convert.ToString(value, CultureInfo.InvariantCulture)}</v></c>";
        }

        private static void Add(ZipArchive archive, string name, string content)
        {
            using var writer = new StreamWriter(archive.CreateEntry(name).Open(), new UTF8Encoding(false));
            writer.Write(content);
        }

        private static List<object[]> Rows(params object[][] rows) => rows.ToList();

        private static object[] Row(params object[] cells) => cells;

        private static List<object[]> SettingRows()
        {
            var rows = Rows(Row("Setting", "Value", "ID"));
            foreach (var field in typeof(GameSettings).GetFields()
                         .Where(field => field.GetCustomAttribute<SheetSettingAttribute>() != null))
            {
                var id = field.GetCustomAttribute<SheetSettingAttribute>().Id;
                var value = id switch
                {
                    "SET-005" or "SET-006" => 7,
                    "SET-013" => 20,
                    "SET-014" => 3,
                    _ => 1
                };
                rows.Add(Row(field.Name, value, id));
            }

            return rows;
        }
    }
}
