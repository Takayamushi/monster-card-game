# SharedEngine

Systems that several games can use. Copying a system's folder into another Unity project must be enough to use it there.

- Nothing here uses this game: no `Game.*` references, no game names, cards, rules or assets. The game uses SharedEngine, never the other way round.
- One folder per system, `Assets/SharedEngine/<System>/`. Inside it, only the folders it needs: `Model/`, `View/`, `Controller/`, `Editor/` and `Tests/EditMode/` or `Tests/PlayMode/`. A scene for trying a system by hand goes in `Tests/Scene/`, with its sample assets.
- Each of those folders has its own assembly and namespace starting with `SharedEngine.<System>`.
- A system's tests use data they make themselves, make no sound, and never use the game's test support.
- A system may use another SharedEngine system only when its design document says so.
- Each system folder has a `README.md` with what the system does, what it uses, its assemblies and its code map. Everything about one system goes there, not in the project's CLAUDE.md, so that it moves with the folder.
