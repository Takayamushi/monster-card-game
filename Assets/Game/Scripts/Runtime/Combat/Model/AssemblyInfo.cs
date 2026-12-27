using System.Runtime.CompilerServices;

// Lets the tests set up monsters and damage without playing the cards for them.
[assembly: InternalsVisibleTo("Game.Combat.EditModeTests")]
[assembly: InternalsVisibleTo("Game.Enemy.EditModeTests")]
