using System.Runtime.CompilerServices;

// Player monsters cannot be placed until cards are built, so the tests place them directly.
[assembly: InternalsVisibleTo("Game.Combat.EditModeTests")]
