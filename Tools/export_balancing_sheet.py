#!/usr/bin/env python3
"""Turns a downloaded balancing sheet (.xlsx) into the game's data files.

Usage: python3 Tools/export_balancing_sheet.py SHEET.xlsx [OUTPUT_FOLDER]

Nothing is written if any entry is bad. Uses only the Python standard library.
"""
import json
import re
import sys
import zipfile
import xml.etree.ElementTree as ET
from pathlib import Path

DEFAULT_OUTPUT = Path(__file__).resolve().parent.parent / "Assets/Game/Data/Resources/GameData"
NS = {"m": "http://schemas.openxmlformats.org/spreadsheetml/2006/main"}
REL_ID = "{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id"

# Keep these in step with GameDataValidator.cs.
BEHAVIOUR_IDS = ["BEH-001", "BEH-002", "BEH-003", "BEH-004", "BEH-005"]
KEYWORD_IDS = ["KEY-001", "KEY-002"]
EFFECT_CODES = {"Damage": "Damage", "Heal": "Heal", "Jump": "Jump", "Push": "Push",
                "Choose target": "ChooseTarget", "Hold": "Hold"}
SETTING_IDS = [f"SET-{number:03d}" for number in range(1, 34)]


def read_workbook(path):
    """Returns {tab name: {row number: {column letters: value}}}."""
    with zipfile.ZipFile(path) as archive:
        names = archive.namelist()
        shared = []
        if "xl/sharedStrings.xml" in names:
            for item in ET.fromstring(archive.read("xl/sharedStrings.xml")).findall("m:si", NS):
                shared.append("".join(t.text or "" for t in item.iter(f"{{{NS['m']}}}t")))
        relations = ET.fromstring(archive.read("xl/_rels/workbook.xml.rels"))
        targets = {r.get("Id"): r.get("Target") for r in relations}
        tabs = {}
        for sheet in ET.fromstring(archive.read("xl/workbook.xml")).find("m:sheets", NS):
            target = targets[sheet.get(REL_ID)].lstrip("/")
            if not target.startswith("xl/"):
                target = "xl/" + target
            rows = {}
            for row in ET.fromstring(archive.read(target)).iter(f"{{{NS['m']}}}row"):
                cells = {}
                for cell in row.findall("m:c", NS):
                    value = cell_value(cell, shared)
                    if value not in (None, ""):
                        cells[re.match(r"[A-Z]+", cell.get("r")).group()] = value
                rows[int(row.get("r"))] = cells
            tabs[sheet.get("name")] = rows
    return tabs


def cell_value(cell, shared):
    kind = cell.get("t", "n")
    if kind == "inlineStr":
        return "".join(t.text or "" for t in cell.iter(f"{{{NS['m']}}}t"))
    node = cell.find("m:v", NS)
    if node is None or node.text is None:
        return None
    if kind == "s":
        return shared[int(node.text)].strip()
    if kind in ("str", "e"):
        return node.text.strip()
    return float(node.text)


class Row:
    def __init__(self, export, tab, number, values):
        self.export, self.tab, self.number, self.values = export, tab, number, values

    def error(self, message):
        label = self.values.get("ID", "no ID")
        self.export.errors.append(f"{self.tab} row {self.number} ({label}): {message}")

    def text(self, column, required=True):
        value = self.values.get(column, "")
        if isinstance(value, float):
            value = str(tidy(value))
        if required and not value:
            self.error(f"'{column}' is empty")
        return value

    def number_in(self, column, required=True, minimum=0, whole=True):
        value = self.values.get(column)
        if value is None:
            if required:
                self.error(f"'{column}' is empty")
            return 0
        if not isinstance(value, float):
            self.error(f"'{column}' must be a number, not '{value}'")
            return 0
        if value < minimum:
            self.error(f"'{column}' must be at least {minimum}, not {tidy(value)}")
        if whole and value != int(value):
            self.error(f"'{column}' must be a whole number, not {value}")
        return tidy(value)


def tidy(value):
    return int(value) if value == int(value) else round(value, 6)


class Export:
    def __init__(self, tabs):
        self.tabs = tabs
        self.errors = []

    def table(self, tab, columns, header_start="A"):
        """Rows below the header row, keyed by header text. Extra columns are ignored."""
        rows = self.tabs.get(tab)
        if rows is None:
            self.errors.append(f"Tab '{tab}' is missing")
            return []
        header_row = next((n for n in sorted(rows) if rows[n].get("A") == columns[0]), None)
        if header_row is None:
            self.errors.append(f"{tab}: no header row starting with '{columns[0]}'")
            return []
        headers = {letter: name for letter, name in rows[header_row].items()}
        missing = [c for c in columns if c not in headers.values()]
        if missing:
            self.errors.append(f"{tab}: missing column(s) {', '.join(missing)}")
            return []
        result = []
        for number in sorted(n for n in rows if n > header_row):
            values = {headers[k]: v for k, v in rows[number].items() if k in headers}
            if values:
                result.append(Row(self, tab, number, values))
        return result

    def entries(self, tab, columns, prefix):
        """A table whose rows each need a name in the first column and a unique ID."""
        rows = self.table(tab, columns + ["ID"])
        seen_ids, seen_names = set(), set()
        for row in rows:
            name = row.text(columns[0])
            entry_id = row.text("ID")
            if entry_id and not re.fullmatch(prefix + r"-\d{3,}", entry_id):
                row.error(f"ID must look like {prefix}-001")
            if entry_id in seen_ids:
                row.error("ID is used twice")
            if name and name in seen_names:
                row.error(f"'{name}' is used twice")
            seen_ids.add(entry_id)
            seen_names.add(name)
        return rows

    def reference(self, row, column, ids_by_name, what, required=True):
        name = row.text(column, required)
        if not name:
            return ""
        if name not in ids_by_name:
            row.error(f"unknown {what} '{name}'")
            return ""
        return ids_by_name[name]

    def run(self):
        files = {}

        behaviours = self.entries("Behaviours", ["Behaviour", "What the monster does"], "BEH")
        for row in behaviours:
            if row.values.get("ID") not in BEHAVIOUR_IDS:
                row.error("this behaviour has no code yet")
        behaviour_ids = {r.values.get("Behaviour"): r.values.get("ID") for r in behaviours}
        files["behaviours"] = [{"id": r.text("ID"), "name": r.text("Behaviour"),
                                "description": r.text("What the monster does")} for r in behaviours]

        keywords = self.entries("Keywords", ["Keyword", "What it does"], "KEY")
        for row in keywords:
            if row.values.get("ID") not in KEYWORD_IDS:
                row.error("this keyword has no code yet")
        keyword_ids = {r.values.get("Keyword"): r.values.get("ID") for r in keywords}
        files["keywords"] = [{"id": r.text("ID"), "name": r.text("Keyword"),
                              "description": r.text("What it does")} for r in keywords]

        points = {r.values.get("Monster"): r for r in self.table("Monster checks", ["Monster", "Points"])}
        monsters = self.entries("Monsters", ["Name", "Behaviour", "Cost", "Health", "Attack", "Move",
                                             "Range", "Speed", "Keyword", "Effect", "Effect amount",
                                             "Defeats to earn"], "MON")
        files["monsters"] = []
        for r in monsters:
            check = points.get(r.values.get("Name"))
            if check is None:
                r.error("has no row on the Monster checks tab")
            files["monsters"].append({
                "id": r.text("ID"), "name": r.text("Name"),
                "behaviourId": self.reference(r, "Behaviour", behaviour_ids, "behaviour"),
                "keywordId": self.reference(r, "Keyword", keyword_ids, "keyword", required=False),
                "cost": r.number_in("Cost"), "health": r.number_in("Health", minimum=1),
                "attack": r.number_in("Attack"), "move": r.number_in("Move"),
                "range": r.number_in("Range", minimum=1), "speed": r.number_in("Speed"),
                "effectAmount": r.number_in("Effect amount", required=False),
                "effectText": r.text("Effect", required=False),
                "defeatsToEarn": r.number_in("Defeats to earn", minimum=1),
                "points": check.number_in("Points", whole=False) if check else 0})
        monster_ids = {r.values.get("Name"): r.values.get("ID") for r in monsters}

        equipment = self.entries("Equipment", ["Name", "Cost", "Copies", "Effect", "Health", "Attack",
                                               "Move", "Range", "Damage blocked"], "EQP")
        files["equipment"] = [{
            "id": r.text("ID"), "name": r.text("Name"), "cost": r.number_in("Cost"),
            "copies": r.number_in("Copies"), "effectText": r.text("Effect", required=False),
            "health": r.number_in("Health", required=False, minimum=-99),
            "attack": r.number_in("Attack", required=False, minimum=-99),
            "move": r.number_in("Move", required=False, minimum=-99),
            "range": r.number_in("Range", required=False, minimum=-99),
            "damageBlocked": r.number_in("Damage blocked", required=False)} for r in equipment]

        abilities = self.entries("Abilities", ["Name", "Cost", "Copies", "Effect", "Type", "Target",
                                               "Amount", "Reach", "Lasts (turns)", "Effect code"], "ABL")
        files["abilities"] = [{
            "id": r.text("ID"), "name": r.text("Name"), "cost": r.number_in("Cost"),
            "copies": r.number_in("Copies"),
            "effect": self.reference(r, "Effect code", EFFECT_CODES, "effect code"),
            "effectText": r.text("Effect", required=False),
            "type": r.text("Type"), "target": r.text("Target"),
            "amount": r.number_in("Amount", required=False),
            "reach": r.number_in("Reach", required=False),
            "lastsTurns": r.number_in("Lasts (turns)", required=False)} for r in abilities]

        settings = self.entries("Settings", ["Setting", "Value"], "SET")
        files["settings"] = [{"id": r.text("ID"), "name": r.text("Setting"),
                              "value": r.number_in("Value", whole=False)} for r in settings]
        values = {s["id"]: s["value"] for s in files["settings"]}
        for setting_id in SETTING_IDS:
            if setting_id not in values:
                self.errors.append(f"Settings: {setting_id} is missing")

        files["encounters"] = self.encounters(monster_ids, values.get("SET-005", 0), values.get("SET-006", 0))

        for name in ("monsters", "encounters", "settings"):
            if not files[name] and not self.errors:
                self.errors.append(f"No {name} found")
        return files

    def encounters(self, monster_ids, width, height):
        columns = ["Name", "Type", "Player monster limit", "Enemy hero health", "Enemy hero square"]
        columns += [f"{kind} {slot}" for slot in (1, 2, 3) for kind in ("Monster", "Square")]
        result = []
        for r in self.entries("Encounters", columns, "ENC"):
            used = set()
            monsters = []
            for slot in (1, 2, 3):
                monster = self.reference(r, f"Monster {slot}", monster_ids, "monster", required=False)
                square = r.text(f"Square {slot}", required=False)
                if bool(r.values.get(f"Monster {slot}")) != bool(square):
                    r.error(f"monster {slot} or its square is missing")
                if square:
                    self.square(r, square, width, height, used)
                if monster:
                    monsters.append({"monsterId": monster, "square": square})
            kind = r.text("Type")
            hero_health, hero_square = 0, ""
            has_health = "Enemy hero health" in r.values
            has_square = "Enemy hero square" in r.values
            if kind == "Leader":
                if not (has_health and has_square):
                    r.error("a Leader encounter needs an enemy hero health and square")
                else:
                    hero_health = r.number_in("Enemy hero health", minimum=1)
                    hero_square = r.text("Enemy hero square")
                    self.square(r, hero_square, width, height, used)
            elif kind == "Wild":
                if has_health or has_square:
                    r.error("a Wild encounter cannot have an enemy hero")
            elif kind:
                r.error(f"type must be Wild or Leader, not '{kind}'")
            if not any(r.values.get(f"Monster {slot}") for slot in (1, 2, 3)):
                r.error("has no monster")
            result.append({"id": r.text("ID"), "name": r.text("Name"), "type": kind,
                           "playerMonsterLimit": r.number_in("Player monster limit"),
                           "monsters": monsters, "enemyHeroHealth": hero_health,
                           "enemyHeroSquare": hero_square})
        return result

    @staticmethod
    def square(row, square, width, height, used):
        match = re.fullmatch(r"([A-Z])([1-9]\d*)", square)
        if not match or ord(match[1]) - ord("A") >= width or int(match[2]) > height:
            row.error(f"square '{square}' is not on the grid")
        if square in used:
            row.error(f"square '{square}' is used twice")
        used.add(square)


def describe_changes(name, old_items, new_items):
    old = {item["id"]: item for item in old_items}
    new = {item["id"]: item for item in new_items}
    lines = [f"{name}: added {key} {new[key]['name']}" for key in new if key not in old]
    lines += [f"{name}: removed {key} {old[key]['name']}" for key in old if key not in new]
    for key in new.keys() & old.keys():
        for field, value in new[key].items():
            if old[key].get(field) != value:
                lines.append(f"{name}: {new[key]['name']} {field} {old[key].get(field)!r} -> {value!r}")
    return sorted(lines)


def export(sheet_path, output):
    """Returns (errors, changes). Writes the files only when there are no errors."""
    run = Export(read_workbook(sheet_path))
    files = run.run()
    if run.errors:
        return run.errors, []
    output = Path(output)
    output.mkdir(parents=True, exist_ok=True)
    changes = []
    for name, items in files.items():
        path = output / f"{name}.json"
        old = json.loads(path.read_text(encoding="utf-8"))["items"] if path.exists() else []
        changes += describe_changes(name, old, items)
        text = json.dumps({"items": items}, indent=2, ensure_ascii=False) + "\n"
        path.write_text(text, encoding="utf-8", newline="\n")
    return [], changes


def main(arguments):
    if not arguments:
        print(__doc__)
        return 2
    errors, changes = export(arguments[0], arguments[1] if len(arguments) > 1 else DEFAULT_OUTPUT)
    if errors:
        print(f"Nothing was written. {len(errors)} problem(s):")
        print("\n".join(errors))
        return 1
    print("\n".join(changes) if changes else "No changes.")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
