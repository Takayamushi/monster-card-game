# UI guide

Read this before any UI work. It covers game screens, in-game interface and editor windows. Update it in the same change that agrees or alters a parameter.

## How UI work is approved

1. **UX pass.** Plain grey layout: what is on screen, where it sits, the flow, every state (empty, disabled, selected, error) and how each input does every action (mouse, gamepad and touch in game). Takayamushi approves it.
2. **Visual pass.** The approved layout with fonts, sizes, colours and icons. Takayamushi approves it. It always starts in a new thread once the UX pass is approved.
3. **Build.** A change to layout or flow goes back to step 1. A change to looks only goes back to step 2.

Editor windows are the exception (agreed): they have no visual pass, so they are built once the UX pass is approved. They work with mouse and keyboard only.

Every pass and its approval is recorded on a board: in-game UI in the [UI and UX tracker](https://claude.ai/artifact/E5DBsggLzBL1vSJoPQastk), editor windows in [Editor Windows UX](https://claude.ai/artifact/P3phjhieAKjYfkS7D1BhVe). Update it when a pass is shown, approved or replaced.

## Technology

- UI Toolkit for all in-game UI and editor windows (agreed). No uGUI and no IMGUI.
- Layout in UXML, looks in USS. No inline styles and no looks set from C#.
- Colours, sizes and spacing are USS variables in one shared theme file. A style sheet never repeats a raw value.
- Class names follow BEM: `block__element--modifier`.
- One UXML and USS pair per component, so it can be reused.
- Runtime panels scale with screen size from a 1920 by 1080 reference. All sizes below are in pixels at that size.
- UI only reads the fight and sends requests. It holds no rules (Model/View/Controller).
- Settings for how things look are adjusted in Unity, not in the balancing sheet (agreed).

## Good practice

### Readability

- Text is at least 18 px. Treat this as the floor, not the usual size ([XAG 101](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/101), PC).
- Text can grow to 200% without cutting off or overlapping (same source, and the design document asks for adjustable card text).
- Contrast is at least 4.5:1 for normal text and important shapes, and 3:1 for text of 36 px or more and inactive items ([XAG 102](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102)).
- Sans-serif for anything that has to be read. A gothic display font is for titles only.
- Never show information by colour alone. Add a shape, icon or label.

### Layout

- The board comes first. UI never covers a square or a piece in the resting view. The one exception is a health badge, which may cover part of a neighbouring piece.
- Keep what is checked often (turn, mana, health) in fixed places.
- Anchor to screen edges and let flex layout adapt. Check 16:9, 16:10, 21:9 and 4:3.
- Show detail on hover or selection, not all at once.

### Input and feedback

- Every in-game action works with mouse, gamepad and touch.
- Nothing needs hover: selection shows the same information.
- With a gamepad or keyboard, something is always focused and the focus is clearly visible.
- Touch targets are at least 48 px, with space between them (starting value).
- Every input gets a visible response at once. An unavailable action looks unavailable and says why.
- No time limits (design document).
- Text is kept out of code so it can be translated, with room for longer languages.

## Agreed parameters

| Parameter | Value |
| --- | --- |
| UI system | UI Toolkit |
| Sides | Round base is yours, spiked base is the enemy's |
| Camera | 40° pitch, 15° yaw, distance 40 (adjustable in Unity) |
| Combat screen layout | Turn strip on top, board in the middle, hand along the bottom, as in the T-20.1 mock-up |
| Health badge | Under each piece, shows current health. Round is yours, pointed is the enemy's |
| Hover or selection | Adds name and maximum health, outlines the square, fades other badges |
| Defeated piece | Loses its badge |
| Damage | White `#FDF4DC` number 36 px on a red `#B8323F` eight point burst, 100 px |
| Heal | `+` number 36 px, `#17192B` on a green `#5BC489` circle, 76 px |
| Defeated piece | "DEFEATED" 28 px on `#1A1D2E`; the piece turns grey and sinks |
| Keyword trigger | The keyword 24 px in a badge shape with the side's border |
| Buttons | 280 by 72 px, `#22263C`, border `#B0C4E0`, text 24 px bold, `#FDF4DC` focus ring |
| Playback | One event at a time; speed is the view settings value times a runtime multiplier (default 1) |
| Board edge labels | None. No letters or numbers around the board |
| Font | Inter for everything that is read. Grenze Gotisch 600 for titles only |
| Badge text | Health 24 px bold, name and maximum 20 px |
| Badge colours | Background `#1A1D2E`, main text `#FDF4DC`, secondary text `#C7CADF` |
| Badge borders | Yours `#B0C4E0` round, enemy `#EE8A93` pointed |
| Selected square | `#FDF4DC` outline; other badges fade to 35% |

### Deck builder and cards

The first visual pass, approved 2026-12-27. Sizes are at 1920 by 1080.

| Parameter | Value |
| --- | --- |
| Title sizes | 44 px screen title, 34 px panel title |
| Text sizes | Card name 19 px bold, preview name 26 px, buttons 18 px, Save 24 px. Nothing under 18 px |
| Background | `#17192B` to `#242037` |
| Panel | `#22263C` |
| Card and button | `#2C3150` |
| Main text and main action | `#FDF4DC` |
| Second text | `#C7CADF` |
| Your side | `#B0C4E0` |
| Mana cost | `#35549E` circle |
| Monster | Circle, band `#5A3F73`, edge `#B79AD6` |
| Equipment | Square, band `#3D5575`, edge `#94B4DC` |
| Ability | Triangle, band `#255E5C`, edge `#7CC6BD` |
| Card art | The type's shape, until there is art |
| Main action button | Filled `#FDF4DC` with dark text |
| Other button | `#2C3150` with a `#B0C4E0` border |
| Unavailable | Dashed border |
| Focus or selection | `#FDF4DC` outline |
| Chosen card | Filled `#B0C4E0` with dark text |
| No more copies | Dashed edge and dimmed art |
| Amber | Not used on this screen |

## Not agreed yet

Only the values above are agreed. The values below are what the approved T-20.1 mock-up showed. They are a starting point for later visual passes.

| Role | Value in the mock-up |
| --- | --- |
| Background | `#17192B` to `#242037` |
| Panel | `#22263C` |
| Board squares | `#525669` and `#606476` |
| Your side | `#B0C4E0` |
| Enemy side | `#C45C68` (4:1 on the badge, too low for small text; badge borders use `#EE8A93`) |
| Active turn | `#E8B25C` with dark text |
| Move highlight | `#5D7592` |

Open points for the visual pass:

- Some mock-up text, such as piece names, is smaller than 18 px.
- The art style guide proposes amber for checkpoints and safe places only, but the mock-up uses it for the active turn.
