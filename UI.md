# UI guide

Read this before any UI work. It covers game screens, in-game interface and editor windows. Update it in the same change that agrees or alters a parameter.

## How UI work is approved

1. **UX pass.** Plain grey layout: what is on screen, where it sits, the flow, every state (empty, disabled, selected, error) and how each input does every action (mouse, gamepad and touch in game). For a game screen, also show it on a wide phone in landscape with its safe area drawn. Takayamushi approves it.
2. **Build.** There is no separate visual pass. Take colours, fonts and sizes from the agreed values below and add any new one here. A change to layout or flow goes back to step 1.

Editor windows work with mouse and keyboard only.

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
- Every game screen respects the phone's safe area, the part of the screen clear of the camera, rounded corners and swipe bar (agreed). Text, buttons and anything else to read or press stay inside it, with the phone either way round. Only backgrounds, the board's surroundings and the dimming behind menus reach the screen edges.
- Show detail on hover or selection, not all at once.

### Input and feedback

- Every in-game action works with mouse, gamepad and touch.
- Nothing needs hover: selection shows the same information.
- With a gamepad or keyboard, something is always focused and the focus is clearly visible.
- Touch targets are at least 48 px, with space between them (starting value).
- The words on a button stay on one line.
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
| Buttons | End turn: 300 by 84 px, filled `#FDF4DC` with `#17192B` text 24 px, `#B0C4E0` on hover. Off: dashed `#C7CADF` outline and text |
| Playback | One event at a time; speed is the view settings value times a runtime multiplier (default 1) |
| Board edge labels | None. No letters or numbers around the board |
| Font | Inter for everything that is read. Grenze Gotisch 600 for titles only |
| Badge text | Health 24 px bold, name and maximum 20 px |
| Badge colours | Background `#1A1D2E`, main text `#FDF4DC`, secondary text `#C7CADF` |
| Badge borders | Yours `#B0C4E0` round, enemy `#EE8A93` pointed |
| Selected square | `#FDF4DC` outline; other badges fade to 35% |

### Combat screen: hand, details, health and mana

Sizes are at 1920 by 1080. Colours are those of the deck builder below.

| Parameter | Value |
| --- | --- |
| Screen margin | 24 px |
| Details of the open card or piece | Top left, 380 px wide, at least 560 px high. Art 210 px for a card and 110 px for a piece; 140 px below 1.7:1 and none below 1.55:1 |
| Health, mana, move and attack | Bottom left, 300 by 226 px |
| Hand | Bottom middle, 348 px from each side. Cards 176 by 206 px, 12 px apart; overlapping down to 116 px, then arrows that count the hidden cards |
| Deck, discard and End turn | Bottom right, 300 px wide. End turn says "Monsters act" or "Enemy's turn" while off, and "Play again" after the fight |
| Turn strip | Top middle, 48 px steps, the current one filled. "Round N" top right |
| Playable card | 4 px `#FDF4DC` outline with a 12 px glow |
| Unplayable card | 3 px dashed `#C7CADF` outline, `#22263C` face, faded art |
| Not enough mana | Cost circle hollow and dashed |
| Selected card | 5 px `#FDF4DC` ring, raised 14 px |
| Mana pips | 26 px. Filled, striped (the selected card would spend it), empty ring (spent), small dot (later round) |
| Move and attack | Solid outline "ready", dashed "used" |
| Selecting | Point to show, click or tap to keep open, again or right click to close. See "Controls while aiming" for what each input does |

### Controls while aiming

The same flow for every input: choose a card or your Cardmancer, the targets light up, aim at one to see the result, confirm. Placing your Cardmancer works the same way.

| Parameter | Value |
| --- | --- |
| Lit square | Lighter fill, `#FDF4DC` outline and a dot |
| Lit piece | `#FDF4DC` corner brackets |
| Aimed target | Stronger fill and a thicker outline |
| Not a target | Dashed outline with the reason in words |
| Result | Only of your own action, on the board and in the panel |
| Panel | Right side, 336 px wide, 100 px from the top: the monster plan's place, so never both |
| Mouse | Point aims, click confirms, right click goes back |
| Keyboard | Arrows go to the next lit target, Enter or Space confirm, Esc goes back, Q and E step through the hand, T ends the turn |
| Gamepad | D-pad or left stick go to the next lit target, A confirms, B goes back, LB and RB step through the hand, Y ends the turn |
| Touch | First tap aims, second confirms, tap off the board goes back |
| Dragging a card | Mouse or touch. Starts after 24 px upwards. Drop on a lit target to play it, off the board to close it |
| Button names | Follow the input used last. Keyboard and gamepad also show them beside the hand and on End turn |

### Monster preview

Shown only for the selected monster of yours, only on your hero's turn, and hidden while anything plays. With nothing selected, or your hero, an enemy or a card selected, the board has no preview marks. Sizes are at 1920 by 1080. Marks on the board have their colours in the view settings.

| Parameter | Value |
| --- | --- |
| Walk and end square | `#FDF4DC` with a `#1A1D2E` outline, lying on the board. A dot per square, a dashed ring where it ends; 0.2 m wide |
| Attack and heal | Curved `#FDF4DC` arrow with a `#1A1D2E` outline, 8 px. Solid for an attack, dotted for a heal. After a walk it starts at the middle of the end square, on the board; a monster that stays put has it start beside its model |
| Expected damage and heal | 76 px, 28 px bold. Damage on a `#B8323F` burst, heal on a `#5BC489` circle, both with a dashed `#FDF4DC` outline |
| Named states | 20 px on `#1A1D2E` in a dashed box: Held, Next round, Stays, Watchful, Defeated, You win |
| Order | When the selected monster acts: "1st", "2nd", 20 px on `#1A1D2E` with a `#B0C4E0` border |
| Plan panel | Right side, 336 px wide, 100 px from the top. `#22263C` with a `#B0C4E0` border; title 34 px, steps 24 px, reason 20 px `#C7CADF` |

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
| Save | Asks "Save your deck?" whenever the deck can be saved, then leaves the deck builder. Same panel as the leave prompt, one line "Saving closes the deck builder.", two buttons 320 px wide: Save (main, focused first) and Keep editing. Esc, B and right click keep editing |
| Card in the list | 195 by 232 px, rows 276 px apart so that a further row peeks in |
| Line by the tabs | How many cards the tab lists, then "sorted by mana cost"; only the count on screens narrower than 1.5:1 |
| Preview buttons | "+ Add" and "− Remove" side by side, each 184 by 60 px |
| Starting hand | One column of 50 px rows, 8 px apart, one per starting card. Past 4 rows it scrolls |
| Empty starting hand slot | "Empty", dashed |
| Scroll bar | 8 px, `#B0C4E0` thumb on a `#11131F` track, only when something is out of view |

### Button hints in menus

Deck builder and Encounter picker, approved 2026-12-29; main menu, approved 2026-12-30. Sizes are at 1920 by 1080. A hint looks like the button names of a fight (`UI/Interface/InputGlyph.uss`).

| Parameter | Value |
| --- | --- |
| Hint | 34 px high, at least 44 px wide, 18 px bold, 2 px `#FDF4DC` border, 7 px corners on `#17192B`. A, B, X and Y are round, at least 34 px wide |
| When | Only when the keyboard or gamepad was used last. Mouse and touch show none, and the buttons take the free room. Hints do not change while a finger or the left mouse button is down |
| In a button | Add, Remove and Start: before the text. Back: after the text, and the button grows. 10 px from the text |
| Outside | Left and right of the filter tabs and of the monster limit buttons |
| Switch hint | Above the card preview, ending at its right edge: "Go to your deck" or "Go to the cards" |
| Unavailable button | Its hint is at 55%. Add loses its light background |
| Main menu | Enter or A in the chosen button only, ending 28 px from its right edge. None while the quit question or the changed deck message is open |

### Encounter picker and leaving a fight

Its own scene, approved 2026-12-28. Sizes are at 1920 by 1080; colours are those of the deck builder.

| Parameter | Value |
| --- | --- |
| Name on screen | "Encounter", never "line-up" |
| Back | 112 by 48 px secondary button, 20 px text, on its own line 14 px above the title. Goes back to the main menu. Hidden, taking no space, when the scene has no menu to go back to |
| List | Left, 380 px wide. Entries at least 96 px high: name 24 px, type and monster count 20 px. Drag or wheel when it does not fit |
| Details | Right, 480 px wide: name 34 px, goal, enemies with health and attack, then the monster limit and Start |
| Board | The real board between the two panels; the camera steps back when it does not fit |
| Monster limit | "Usual: N", the fewest and the most, 56 px high. The chosen one is filled `#B0C4E0` with a check mark |
| Start | 84 px high, the main action button |
| Picked entry | Filled `#B0C4E0` with dark text and a `#FDF4DC` outline around it |
| Encounters button | In a fight started from the picker: 200 by 48 px, 160 px from the right edge |
| Leaving question | 720 px panel over a dimmed screen. Keep fighting is focused first |
| Result | In place of deck, discard and End turn: "You won" or "You lost" 34 px, Play again, and Encounters focused first |
| Keys | In a fight, back to the picker is Backspace or View. In the picker, Back is Esc or B, and Q and E or LB and RB also change the limit. Confirm is Enter or A |

### Main menu

Its own scene, approved 2026-12-29. Sizes are at 1920 by 1080; colours are those of the deck builder.

| Parameter | Value |
| --- | --- |
| Title | "Monster Card Game" on two lines, 72 px bold, 40 px above the buttons |
| Column | 96 px from the left and 420 px wide; 72 and 400 px on screens narrower than 1.5:1. Centred top to bottom |
| Buttons | Encounters, Deck builder, Settings, Quit. 84 px high, 18 px apart, 26 px text on the left, 28 px in. All look alike, as other buttons |
| Chosen button | 5 px `#FDF4DC` ring, 3 px off the button. Hidden after a touch. With the keyboard or gamepad it also holds its button hint |
| Board | The real board with the enemies of one Encounter and no badges, in the room right of the buttons |
| Quit question | 720 px panel over a dimmed screen. Stay is focused first; buttons 72 px high, 22 px text. |
| Phones and tablets | No Quit button |
| Changed deck message | Opens over the menu at the start, only when the saved deck had to be adjusted. Looks like the quit question, with the same 720 px panel and buttons. Lists 10 px apart, card names 20 px; several copies are named once, as "Gust ×2" |
| Message buttons | OK (focused first) and Deck builder. Esc, B and right click do what OK does |

### Encounter menu and Settings

Approved 2026-12-29. Sizes are at 1920 by 1080. Colours are those of the deck builder.

| Parameter | Value |
| --- | --- |
| Menu button | Three bars, 56 by 48 px, top right. "Round N" ends 96 px and "‹ Encounters" (168 px wide) 222 px from the right |
| Full screen overlay | Menu, Settings and Controls fill the screen over what opened them, dimmed to `rgba(12, 13, 24, 0.9)`, with no panel |
| Back | "‹ Back" top left, 112 by 48 px, 20 px text. Esc, B and right click also go one step back |
| Menu buttons | 480 by 84 px, 18 px apart, centred 26 px text. No title |
| Settings | 960 px wide, fits 1280 by 980 px. Title 34 px, setting names 24 px, notes and choices 20 px, choices 56 px high |
| Chosen choice | Filled `#FDF4DC`, dark text and a tick |
| Chosen row or button | 5 px `#FDF4DC` outline |
| Controls list | 1280 px wide, rows 62 px, 20 px text, keys in bordered caps |
| Quit question | The only small panel, 720 px wide, like "Leave this fight?", with Stay chosen |
| Animation speed | Slow, Normal, Fast, Very fast: 0.5, 1, 2 and 4 times the view settings speed (adjustable in Unity) |

### Phone safe areas

Every game screen, approved 2026-12-30. Sizes are at 1920 by 1080. It works the same on Android and iPhone, with no check for the platform: a computer reports its whole screen as safe, so its gaps are 0. A new screen calls `SafeAreaFitter.Fit` with its layer and gives each panel the classes `safe-left`, `safe-right`, `safe-bottom` or `safe-centre` (a dimmed cover with centred content) for the edges it keeps to.

| Parameter | Value |
| --- | --- |
| Side gap | The larger of the left and right safe area insets, plus 8 px, minus the 24 px screen margin, never below 0. The same on both sides, so nothing moves when the phone is turned round |
| Bottom gap | The same with the bottom inset |
| Panels, text and buttons | Keep their own margin and add the gaps |
| Full screen | Backgrounds, the board's surroundings, the dimming behind menus, and the layers that place badges and marks on the board |
| Board in a fight | Moves up by the bottom gap, as the hand does |
| Board in the main menu and Encounter picker | Fits the room between the moved panels |
| Deck builder card list | Ends 24 px above the bottom gap instead of 8 px, only when there is a bottom gap |
| LB and RB above a scrolling hand | 64 px in from the ends of the hand, only when there is a side gap |
| Sizes to check with | iPhone 16 Pro: 874 by 402 points, insets 62 left and right, 21 bottom. A 20:9 Android phone with the camera on one side, both ways round |

### World map

One fixed screen seen straight on, approved 2026-12-30. Sizes are at 1920 by 1080; colours are in the world map's view settings.

| Parameter | Value |
| --- | --- |
| Area always on screen | The middle 1440 by 1080, so a 4:3 screen shows every node. Wider screens show more land |
| Node names | 24 px bold, main text colour with a 2 px `#17192B` outline |
| Nodes | Round stops, a diamond with a tree for the zone, a flag on the last one |
| Closed gate | Two posts and a door across the path, with a padlock beside it |
| Top right corner | Kept free for the menu button |

### World map travel

Approved 2026-12-31. Sizes are at 1920 by 1080. Walking is by holding a direction: arrows or WASD, left stick or D-pad, or a finger or the left mouse button, whose direction is where it is, seen from the hero. The direction is taken when the press begins and when it moves, so a still finger keeps walking the same way. Enter, Space or A interact; Esc or B close a message.

| Parameter | Value |
| --- | --- |
| Walking speed | 110 px a second (adjustable in Unity) |
| Arrows | 34 by 40 px, main text colour with a 5 px `#17192B` outline, on each way open, clear of the hero. Hidden while walking |
| Button | Above the hero's node: 72 px high, 22 px bold, main action colours, its bottom 105 px above the node. While the message is open it says "Close" and looks like other buttons |
| Message | 430 px wide, `#22263C` with a 3 px `#B0C4E0` border, 24 and 20 px text, 12 px above the button |
| Press and hold | No indicator: the hero walking shows the direction. A press within 60 px of the spot the hero stands on has no direction |
| First hint | 56 px high, 20 px text, 24 px from the top, until the hero reaches a node |

### Dialogue screen

A panel along the bottom that shows one speaker at a time, approved 2026-12-31. Sizes are at 1920 by 1080; colours are those of the deck builder. The times are in the dialogue view settings (adjustable in Unity).

| Parameter | Value |
| --- | --- |
| Panel | 1480 px wide or the screen less 24 px each side, at least 234 px high, 24 px from the bottom, plus the safe area gaps. A longer line makes it grow upwards |
| Picture | 174 by 174 px, on the left. None for a narrator or a speaker without one |
| Name | 28 px, `#B0C4E0` |
| Text | 32 px with 43 px lines, room for three lines |
| Appearing | Letter by letter, 0.03 seconds each; 0 shows the line at once. No word moves while it appears |
| Next and Close | 22 px, bottom right, only once the whole line is shown, with a button hint for keyboard or gamepad |
| Hold to skip | 20 px `#C7CADF` under Next, always shown. A 28 px wheel beside it fills from 0.15 to 0.5 seconds held, stays full while lines pass 0.2 seconds each and empties on letting go |
| Inputs | Left click or tap anywhere, Enter or Space, A. Holding the same one skips. There is no other way out |
| Opening press | Does nothing else; a hold that reached the end must be let go before it counts again |

### Overworld menu

The menu over the zone and the world map, approved 2026-12-29. Sizes are at 1920 by 1080; colours are those of the deck builder.

| Parameter | Value |
| --- | --- |
| Menu button | Top right, 56 px high, 20 px text, with the key name before "Menu" for keyboard (Esc) or gamepad (Start). Hidden while the menu is open |
| Layout | The world dimmed to `rgba(23, 25, 43, 0.65)`. List 400 px wide, 48 px from the edges; on screens narrower than 1.5:1, 340 and 32 px. The chosen screen fills the right, 32 px from the list |
| Title and Close | "Menu" 44 px; "× Close" 56 px high |
| Entries | 76 px high, 12 px apart, 24 px text on the left. Settings and Quit game 16 px further from the screens above them. An entry appears only when its screen exists |
| Chosen entry | Filled `#B0C4E0` with dark text; 5 px `#FDF4DC` ring while the keys are in the list, hidden after a touch |
| Key names | Under the list, only for keyboard or gamepad: choose and close in the list; other screen and back inside a screen |
| Inputs | Up and down choose; Enter, A or right go into a screen; Q and E or LB and RB change screen; Esc, B or right click go back one step; the gamepad's Menu button closes from anywhere. Settings and Quit game open only with Enter, A, a click or a tap |
| Not open | During a conversation or a change of rooms. Esc closes a world map message first |

### Walking around a zone

Agreed on 1 January 2027. Sizes are at 1920 by 1080.

| Part | Value |
| --- | --- |
| Thumbstick ring | 360 px across, 6 px `#FDF4DC` border, filled `#1A1D2E` at 45%. Only a drag that starts at the bottom left (left 35%, lower 50% of the screen) brings it up, where the thumb landed, after 24 px |
| Thumbstick knob | 150 px across, `#FDF4DC` with a 4 px `#1A1D2E` border |
| Ring on a clicked spot | On the ground, 1.35 m radius, `#FDF4DC` with a `#1A1D2E` edge |
| Way to the world map | A `#B0C4E0` banner with a `#17192B` four-point star on a pole behind the path, and a `#FDF4DC` arrow with a `#17192B` edge on the path, pointing out. Ways to another room stay plain paths |
| Name over that banner | "World map ›", 24 px bold in a 48 px box, `#1A1D2E` with a 3 px `#B0C4E0` border. Inside the safe area, takes no press, hidden during the fade |
| Fade between rooms | To `#17192B`, 0.25 s each way (set in the zone's view settings) |
| Held press | The mouse button, or a finger away from the thumbstick's corner, walks to where it is and follows it while held |
| Presses | A press that starts on a button or outside the phone's safe area does not walk. The stick's ring may reach past the safe area |

## Not agreed yet

Only the values above are agreed. The values below are what the approved T-20.1 mock-up showed. They are a starting point for later UX passes.

| Role | Value in the mock-up |
| --- | --- |
| Background | `#17192B` to `#242037` |
| Panel | `#22263C` |
| Board squares | `#525669` and `#606476` |
| Your side | `#B0C4E0` |
| Enemy side | `#C45C68` (4:1 on the badge, too low for small text; badge borders use `#EE8A93`) |
| Active turn | `#E8B25C` with dark text |
| Move highlight | `#5D7592` |

Open points:

- Some mock-up text, such as piece names, is smaller than 18 px.
- The art style guide proposes amber for checkpoints and safe places only, but the mock-up uses it for the active turn.
