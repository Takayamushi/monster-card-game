import json
import sys
import tempfile
import unittest
import zipfile
from pathlib import Path
from xml.sax.saxutils import escape

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
import export_balancing_sheet as tool  # noqa: E402

MAIN = "http://schemas.openxmlformats.org/spreadsheetml/2006/main"
RELS = "http://schemas.openxmlformats.org/officeDocument/2006/relationships"


def column(index):
    return chr(ord("A") + index)


def cell(reference, value):
    if value is None:
        return ""
    if isinstance(value, str):
        return f'<c r="{reference}" t="inlineStr"><is><t>{escape(value)}</t></is></c>'
    return f'<c r="{reference}"><v>{value}</v></c>'


def write_xlsx(path, tabs):
    with zipfile.ZipFile(path, "w") as archive:
        sheets, relations = "", ""
        for number, (name, rows) in enumerate(tabs.items(), 1):
            sheets += f'<sheet name="{name}" sheetId="{number}" r:id="rId{number}"/>'
            relations += f'<Relationship Id="rId{number}" Target="worksheets/sheet{number}.xml"/>'
            body = "".join(
                f'<row r="{r}">' + "".join(cell(f"{column(c)}{r}", v) for c, v in enumerate(row)) + "</row>"
                for r, row in enumerate(rows, 1))
            archive.writestr(f"xl/worksheets/sheet{number}.xml",
                             f'<worksheet xmlns="{MAIN}"><sheetData>{body}</sheetData></worksheet>')
        archive.writestr("xl/workbook.xml",
                         f'<workbook xmlns="{MAIN}" xmlns:r="{RELS}"><sheets>{sheets}</sheets></workbook>')
        archive.writestr("xl/_rels/workbook.xml.rels",
                         f'<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">{relations}</Relationships>')


def sample():
    settings = [["Setting", "Value", "ID"]]
    for number, setting_id in enumerate(tool.SETTING_IDS, 1):
        value = 7 if setting_id in ("SET-005", "SET-006") else number
        settings.append([f"Setting {number}", value, setting_id])
    return {
        "Behaviours": [["Behaviour", "What the monster does", "ID"], ["Hunter", "Attacks", "BEH-001"]],
        "Keywords": [["Keyword", "What it does", "ID"], ["Watchful", "Watches", "KEY-002"]],
        "Monsters": [["Name", "Behaviour", "Cost", "Health", "Attack", "Move", "Range", "Speed", "Keyword",
                      "Effect", "Effect amount", "Defeats to earn", "ID"],
                     ["Hound", "Hunter", 3, 5, 3, 3, 1, 4, "Watchful", None, None, 3, "MON-001"]],
        "Monster checks": [["Average", 6], [None], [None], ["Monster", "Points"], ["Hound", 18.5]],
        "Equipment": [["Name", "Cost", "Copies", "Effect", "Health", "Attack", "Move", "Range",
                       "Damage blocked", "ID"],
                      ["Blade", 1, 2, "+1 attack", None, 1, None, None, None, "EQP-001"]],
        "Abilities": [["Name", "Cost", "Copies", "Effect", "Type", "Target", "Amount", "Reach",
                       "Lasts (turns)", "Effect code", "ID"],
                      ["Snare", 2, 2, "Holds", "Control", "Enemy monster", None, 3, 1, "Hold", "ABL-001"]],
        "Encounters": [["Name", "Type", "Player monster limit", "Monster 1", "Square 1", "Monster 2", "Square 2",
                        "Monster 3", "Square 3", "Enemy hero health", "Enemy hero square", "ID"],
                       ["Lone", "Wild", 1, "Hound", "D6", None, None, None, None, None, None, "ENC-001"]],
        "Settings": settings,
    }


class ExportTests(unittest.TestCase):
    def setUp(self):
        folder = tempfile.TemporaryDirectory()
        self.addCleanup(folder.cleanup)
        self.sheet = Path(folder.name) / "sheet.xlsx"
        self.output = Path(folder.name) / "out"

    def export(self, tabs):
        write_xlsx(self.sheet, tabs)
        return tool.export(self.sheet, self.output)

    def read(self, name):
        return json.loads((self.output / f"{name}.json").read_text(encoding="utf-8"))["items"]

    def test_every_tab_arrives_with_its_values(self):
        errors, _ = self.export(sample())

        self.assertEqual([], errors)
        monster = self.read("monsters")[0]
        self.assertEqual(("BEH-001", "KEY-002", 5, 18.5),
                         (monster["behaviourId"], monster["keywordId"], monster["health"], monster["points"]))
        self.assertEqual(1, self.read("equipment")[0]["attack"])
        self.assertEqual("Hold", self.read("abilities")[0]["effect"])
        self.assertEqual([{"monsterId": "MON-001", "square": "D6"}], self.read("encounters")[0]["monsters"])
        self.assertEqual(33, len(self.read("settings")))

    def test_changes_are_listed(self):
        self.export(sample())
        tabs = sample()
        tabs["Monsters"][1][3] = 6

        _, changes = self.export(tabs)

        self.assertEqual(["monsters: Hound health 5 -> 6"], changes)

    def test_reordered_and_extra_columns_still_work(self):
        tabs = sample()
        tabs["Equipment"] = [["Name", "Note", "ID", "Attack", "Cost", "Copies", "Effect", "Health", "Move",
                              "Range", "Damage blocked"],
                             ["Blade", "mine", "EQP-001", 1, 1, 2, None, None, None, None, None]]

        errors, _ = self.export(tabs)

        self.assertEqual([], errors)
        self.assertEqual(1, self.read("equipment")[0]["attack"])

    def test_each_bad_entry_is_reported_and_old_files_stay(self):
        self.export(sample())
        before = (self.output / "monsters.json").read_text(encoding="utf-8")
        cases = [
            ("Monsters", 3, "lots", "must be a number"),
            ("Monsters", 3, None, "is empty"),
            ("Monsters", 3, -1, "at least"),
            ("Monsters", 1, "Dancer", "unknown behaviour"),
            ("Monsters", 8, "Flying", "unknown keyword"),
            ("Monsters", 12, None, "'ID' is empty"),
            ("Abilities", 9, "Explode", "unknown effect code"),
            ("Encounters", 3, "Dragon", "unknown monster"),
            ("Encounters", 4, "H1", "not on the grid"),
            ("Encounters", 9, 20, "cannot have an enemy hero"),
            ("Encounters", 1, "Leader", "needs an enemy hero"),
        ]
        for tab, index, value, expected in cases:
            with self.subTest(expected=expected):
                tabs = sample()
                tabs[tab][1][index] = value
                if tab == "Monsters":
                    tabs[tab][1][5] = 9  # a change that must not be written

                errors, _ = self.export(tabs)

                self.assertTrue(any(expected in error for error in errors), errors)
                self.assertEqual(before, (self.output / "monsters.json").read_text(encoding="utf-8"))

    def test_missing_tab_column_and_setting_are_reported(self):
        tabs = sample()
        del tabs["Keywords"]
        tabs["Equipment"][0][1] = "Price"
        tabs["Settings"].pop()

        errors, _ = self.export(tabs)

        text = "\n".join(errors)
        for expected in ("'Keywords' is missing", "missing column(s) Cost", "SET-033 is missing"):
            self.assertIn(expected, text)


if __name__ == "__main__":
    unittest.main()
