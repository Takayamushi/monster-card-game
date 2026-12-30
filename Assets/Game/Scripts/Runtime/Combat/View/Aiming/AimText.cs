using Game.Interface.View;
using System.Collections.Generic;
using Game.Data;

namespace Game.Combat.View
{
    /// <summary>Every word shown while aiming.</summary>
    public static class AimText
    {
        public const string Watchful = "Watchful";
        public const string Held = "Held";
        public const string Jumps = "You jump here.";
        public const string PlacementTitle = "Place your Cardmancer";
        public const string PlacementInstruction =
            "Choose a square in your first two rows. You can read every card and enemy first.";
        public const string HeroTitle = "Your Cardmancer";
        public const string SecondChoiceInstruction = "Choose the enemy it should attack.";
        public const string StartHere = "Start here";
        public const string WalkHere = "Walk here";
        public const string Attack = "Attack";
        public const string PlayIt = "Play it";
        public const string PlaceIt = "Place it";
        public const string ChooseIt = "Choose it";

        private const string GoBack = "Go back";

        public static string HeroInstruction(bool hasMoved, bool hasAttacked)
        {
            if (hasMoved)
                return "Choose an enemy to attack. You have already moved.";
            return hasAttacked
                ? "Choose a square to walk to. You have already attacked."
                : "Choose a square to walk to, or an enemy to attack.";
        }

        public static string CardInstruction(CardDefinition card, int rangeFromHero, int placementDistance)
        {
            if (card is MonsterCard)
                return $"Choose a free square within {Squares(placementDistance)} of you.";
            if (card is EquipmentCard)
                return "Choose yourself or one of your monsters.";
            var within = rangeFromHero > 0 ? $" within {Squares(rangeFromHero)}" : "";
            if (PlayerActionOptions.UsesSquare(card))
                return $"Choose a free square{within} of you.";
            var target = ((AbilityCard)card).allowedTarget switch
            {
                AllowedTarget.AnyEnemy => "an enemy" + within,
                AllowedTarget.HeroOrOwnMonster => "yourself or one of your monsters" + within,
                AllowedTarget.Hero => "yourself",
                AllowedTarget.AnyPiece => "another piece" + within,
                AllowedTarget.OwnMonster => "one of your monsters" + within,
                _ => "an enemy monster" + within
            };
            return $"Choose {target}.";
        }

        public static string Walks(int squareCount) => $"Walks {Squares(squareCount)}.";

        public static string Pushed(Piece piece, int squareCount) =>
            $"{Subject(piece)} {Verb(piece, "are", "is")} pushed {Squares(squareCount)}.";

        public static string Takes(Piece piece, int damage, bool isDefeated) =>
            $"{Subject(piece)} {Verb(piece, "take", "takes")} {damage} damage"
            + (isDefeated ? $" and {Verb(piece, "are", "is")} defeated." : ".");

        public static string WatchfulHit(Piece watchful, Piece target, int damage, bool isDefeated) =>
            $"{PieceName.Of(watchful)} hits {Object(target)} for {damage} on the way."
            + (isDefeated ? $" {Subject(target)} {Verb(target, "are", "is")} defeated." : "");

        public static string Heals(Piece piece, int healthRestored) =>
            $"{Subject(piece)} {Verb(piece, "get", "gets")} {healthRestored} health back.";

        public static string CannotMove(Piece piece) => $"{Subject(piece)} can\u2019t move on its next turn.";

        public static string Gets(Piece piece, string what) =>
            $"{Subject(piece)} {Verb(piece, "get", "gets")} {what}.";

        public static string WillAttack(Piece attacker, Piece target) =>
            $"{Subject(attacker)} attacks {Object(target)}.";

        public static string Arrives(bool actsThisRound) => actsThisRound
            ? "Arrives here. It acts this round."
            : "Arrives here. It acts from next round.";

        public static string Ends(CombatSide winningSide) =>
            winningSide == CombatSide.Player ? "You win." : "You lose.";

        /// <summary>Each change to a piece's numbers, such as "+1 attack".</summary>
        public static List<string> StatChanges(Piece before, Piece after)
        {
            var changes = new List<string>();
            AddChange(changes, after.AttackDamage - before.AttackDamage, "attack");
            AddChange(changes, after.MoveDistance - before.MoveDistance, "move");
            AddChange(changes, after.AttackRange - before.AttackRange, "range");
            AddChange(changes, after.MaximumHealth - before.MaximumHealth, "health");
            AddChange(changes, after.BlockedDamage - before.BlockedDamage, "block");
            return changes;
        }

        /// <summary>The buttons of the input used last, and what they do now.</summary>
        public static List<AimPrompt> Prompts(InputDeviceType inputDeviceType, string actionName, bool canGoBack,
            bool isDragging, bool hasSquareTargets)
        {
            var prompts = new List<AimPrompt>();
            var nextTarget = hasSquareTargets ? "Next lit square" : "Next lit target";
            if (isDragging)
            {
                prompts.Add(new AimPrompt("Let go", actionName));
                prompts.Add(new AimPrompt("Drag off the board", GoBack));
                return prompts;
            }

            switch (inputDeviceType)
            {
                case InputDeviceType.Gamepad:
                    prompts.Add(new AimPrompt("A", actionName, true));
                    if (canGoBack)
                        prompts.Add(new AimPrompt("B", GoBack, true));
                    prompts.Add(new AimPrompt("D-pad", nextTarget));
                    break;
                case InputDeviceType.Keyboard:
                    prompts.Add(new AimPrompt("Enter", actionName));
                    if (canGoBack)
                        prompts.Add(new AimPrompt("Esc", GoBack));
                    prompts.Add(new AimPrompt("Arrows", nextTarget));
                    break;
                case InputDeviceType.Touch:
                    prompts.Add(new AimPrompt("Tap again", actionName));
                    if (canGoBack)
                        prompts.Add(new AimPrompt("Tap off the board", GoBack));
                    break;
                default:
                    prompts.Add(new AimPrompt("Click", actionName));
                    if (canGoBack)
                        prompts.Add(new AimPrompt("Right click", GoBack));
                    break;
            }

            return prompts;
        }

        private static void AddChange(List<string> changes, int amount, string statName)
        {
            if (amount != 0)
                changes.Add($"{(amount > 0 ? "+" : "\u2212")}{System.Math.Abs(amount)} {statName}");
        }

        private static string Squares(int count) => count == 1 ? "1 square" : $"{count} squares";

        private static bool IsPlayerHero(Piece piece) => piece is HeroPiece && piece.Side == CombatSide.Player;

        private static string Subject(Piece piece) => IsPlayerHero(piece) ? "You" : PieceName.Of(piece);

        private static string Object(Piece piece) => IsPlayerHero(piece) ? "you" : PieceName.Of(piece);

        private static string Verb(Piece piece, string ofYou, string ofAnother) =>
            IsPlayerHero(piece) ? ofYou : ofAnother;
    }
}
