using System.Collections.Generic;
using System.Linq;
using Game.Data;
using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>Turns the preview of an aimed action into its marks and words.</summary>
    public static class AimPictureReader
    {
        /// <summary>Fills in what the action would do. Changes nothing in the fight.</summary>
        public static void Read(AimPicture aimPicture, Encounter encounter, CombatAction combatAction)
        {
            var actionPreview = encounter.PreviewAction(combatAction);
            // The player chooses where to start before any card is drawn, so nothing is told about it.
            if (!actionPreview.ActionReport.IsAllowed || combatAction is PlaceHeroAction)
                return;

            var sentences = new List<string>();
            var combatResults = actionPreview.ActionReport.CombatResults;
            var walkedSquareCount = 0;
            var walkerPieceNumber = 0;
            var watchfulPieceNumber = 0;

            foreach (var combatResult in combatResults)
            {
                switch (combatResult)
                {
                    case PieceMovedResult moved:
                        walkerPieceNumber = moved.PieceNumber;
                        walkedSquareCount += moved.Path.Count - 1;
                        AddPath(aimPicture, moved.Path);
                        break;
                    case PiecePushedResult pushed:
                        AddPath(aimPicture, pushed.Path);
                        sentences.Add(AimText.Pushed(encounter.FindPiece(pushed.PieceNumber), pushed.Path.Count - 1));
                        break;
                    case PieceJumpedResult _:
                        sentences.Add(AimText.Jumps);
                        break;
                    case PieceAttackedResult attacked:
                        AddArrow(aimPicture, encounter, attacked.AttackerPieceNumber, attacked.TargetPieceNumber);
                        break;
                    case WatchfulHitResult watchfulHit:
                        watchfulPieceNumber = watchfulHit.WatchfulPieceNumber;
                        AddWord(aimPicture, encounter, watchfulHit.TargetPieceNumber, AimText.Watchful);
                        break;
                    case PieceDamagedResult damaged:
                        AddDamage(aimPicture, encounter, damaged, combatResults, sentences, watchfulPieceNumber);
                        watchfulPieceNumber = 0;
                        break;
                    case PieceHealedResult healed:
                        AddHeal(aimPicture, encounter, healed, sentences);
                        break;
                    case PieceHeldResult held:
                        AddWord(aimPicture, encounter, held.PieceNumber, AimText.Held);
                        sentences.Add(AimText.CannotMove(encounter.FindPiece(held.PieceNumber)));
                        break;
                    case CardEquippedResult equipped:
                        AddEquipment(aimPicture, encounter, actionPreview.Outcome, equipped, sentences);
                        break;
                    case TargetChosenResult targetChosen:
                        AddArrow(aimPicture, encounter, targetChosen.PieceNumber, targetChosen.TargetPieceNumber);
                        sentences.Add(AimText.WillAttack(encounter.FindPiece(targetChosen.PieceNumber),
                            encounter.FindPiece(targetChosen.TargetPieceNumber)));
                        break;
                    case PiecePlacedResult placed:
                        var monsterPiece = actionPreview.Outcome.FindPiece(placed.PieceNumber) as MonsterPiece;
                        if (monsterPiece != null)
                            sentences.Add(AimText.Arrives(monsterPiece.HasKeyword(MonsterKeyword.BattleReady)));
                        break;
                    case EncounterEndedResult ended:
                        sentences.Add(AimText.Ends(ended.WinningSide));
                        break;
                }
            }

            if (walkerPieceNumber != 0)
                sentences.Insert(0, AimText.Walks(walkedSquareCount));
            aimPicture.Result = string.Join(" ", sentences);
        }

        /// <summary>A walk stopped by a Watchful hit comes in parts that share a square.</summary>
        private static void AddPath(AimPicture aimPicture, IReadOnlyList<Vector2Int> path)
        {
            foreach (var square in path)
            {
                if (aimPicture.walkPath.Count == 0 || aimPicture.walkPath[aimPicture.walkPath.Count - 1] != square)
                    aimPicture.walkPath.Add(square);
            }
        }

        private static void AddArrow(AimPicture aimPicture, Encounter encounter, int fromPieceNumber,
            int toPieceNumber)
        {
            var from = encounter.FindPiece(fromPieceNumber);
            var to = encounter.FindPiece(toPieceNumber);
            if (from != null && to != null)
                aimPicture.arrowMarks.Add(new AimArrowMark(from.Square, to.Square));
        }

        private static void AddWord(AimPicture aimPicture, Encounter encounter, int pieceNumber, string text)
        {
            var piece = encounter.FindPiece(pieceNumber);
            if (piece != null)
                aimPicture.wordMarks.Add(new AimWordMark(piece.Square, text));
        }

        private static void AddDamage(AimPicture aimPicture, Encounter encounter, PieceDamagedResult damaged,
            IReadOnlyList<CombatResult> combatResults, List<string> sentences, int watchfulPieceNumber)
        {
            var piece = encounter.FindPiece(damaged.PieceNumber);
            if (piece == null)
                return;
            var isDefeated = combatResults.OfType<PieceDefeatedResult>()
                .Any(defeated => defeated.PieceNumber == damaged.PieceNumber);
            var amountMark = AmountOf(aimPicture, piece, false);
            amountMark.Amount += damaged.Damage;
            amountMark.IsDefeated = isDefeated && damaged.HealthLeft <= 0;
            sentences.Add(watchfulPieceNumber != 0
                ? AimText.WatchfulHit(encounter.FindPiece(watchfulPieceNumber), piece, damaged.Damage,
                    amountMark.IsDefeated)
                : AimText.Takes(piece, damaged.Damage, amountMark.IsDefeated));
        }

        private static void AddHeal(AimPicture aimPicture, Encounter encounter, PieceHealedResult healed,
            List<string> sentences)
        {
            var piece = encounter.FindPiece(healed.PieceNumber);
            if (piece == null)
                return;
            AmountOf(aimPicture, piece, true).Amount += healed.HealthRestored;
            sentences.Add(AimText.Heals(piece, healed.HealthRestored));
        }

        private static AimAmountMark AmountOf(AimPicture aimPicture, Piece piece, bool isHeal)
        {
            var amountMark = aimPicture.amountMarks.Find(mark =>
                mark.PieceNumber == piece.PieceNumber && mark.IsHeal == isHeal);
            if (amountMark != null)
                return amountMark;
            amountMark = new AimAmountMark(piece.PieceNumber, piece.Square, isHeal);
            aimPicture.amountMarks.Add(amountMark);
            return amountMark;
        }

        /// <summary>What a piece gains is found by comparing it before and after.</summary>
        private static void AddEquipment(AimPicture aimPicture, Encounter encounter, Encounter outcome,
            CardEquippedResult equipped, List<string> sentences)
        {
            var before = encounter.FindPiece(equipped.PieceNumber);
            var after = outcome.FindPiece(equipped.PieceNumber);
            if (before == null || after == null)
                return;

            var changes = AimText.StatChanges(before, after);
            foreach (var change in changes)
                aimPicture.wordMarks.Add(new AimWordMark(before.Square, change));
            sentences.Add(AimText.Gets(before, changes.Count > 0
                ? string.Join(" and ", changes)
                : equipped.Card.Card.displayName));
        }
    }
}
