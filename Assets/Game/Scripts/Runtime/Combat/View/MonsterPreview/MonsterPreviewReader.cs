using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>
    /// Turns the fight's preview of the monster turns into the marks and words to show. Every number comes from the
    /// preview's results, so it holds no rules of its own.
    /// </summary>
    public class MonsterPreviewReader
    {
        private readonly Encounter encounter;
        private readonly MonsterPreviewPicture picture = new MonsterPreviewPicture();
        private readonly List<MonsterPreviewContribution> contributions = new List<MonsterPreviewContribution>();

        /// <summary>Where each piece stands at this point of the coming turns.</summary>
        private readonly Dictionary<int, Vector2Int> squares;

        private readonly int selectedPieceNumber;

        private MonsterPreviewReader(Encounter encounter, int selectedPieceNumber)
        {
            this.encounter = encounter;
            this.selectedPieceNumber = selectedPieceNumber;
            squares = encounter.Pieces.ToDictionary(piece => piece.PieceNumber, piece => piece.Square);
        }

        /// <summary>
        /// What to show while the player's hero has the turn. A selected piece that is not one of the player's
        /// monsters changes nothing.
        /// </summary>
        public static MonsterPreviewPicture Read(Encounter encounter, int selectedPieceNumber = 0)
        {
            var activePiece = encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber);
            if (!(activePiece is HeroPiece) || activePiece.Side != CombatSide.Player)
                return new MonsterPreviewPicture();

            var selectsOwnMonster = encounter.FindPiece(selectedPieceNumber) is MonsterPiece monster
                                    && monster.Side == CombatSide.Player;
            return new MonsterPreviewReader(encounter, selectsOwnMonster ? selectedPieceNumber : 0).ReadAll();
        }

        private MonsterPreviewPicture ReadAll()
        {
            var monsterTurnPreviews = encounter.PreviewMonsterTurns();
            for (var index = 0; index < monsterTurnPreviews.Count; index++)
                ReadTurn(monsterTurnPreviews[index], index + 1);

            // After the winning hit nobody else has a plan. Otherwise a monster without one is waiting.
            if (contributions.All(contribution => contribution.Outcome != MonsterPreviewOutcome.Won))
                AddWaitingMonsters(monsterTurnPreviews);

            AddAmounts();
            Highlight();
            return picture;
        }

        private void ReadTurn(MonsterTurnPreview monsterTurnPreview, int turnNumber)
        {
            var monsterPlan = monsterTurnPreview.MonsterPlan;
            var pieceNumber = monsterPlan.PieceNumber;
            var monster = (MonsterPiece)encounter.FindPiece(pieceNumber);
            var isHeld = monster.TurnsHeld > 0;
            var path = new List<Vector2Int> { squares[pieceNumber] };
            var steps = new List<string>();
            var arrives = true;
            var acts = false;
            var watcherName = string.Empty;
            var hitByWatchful = false;
            var attacked = false;
            MonsterPreviewContribution latest = null;

            foreach (var combatResult in monsterTurnPreview.CombatResults)
            {
                switch (combatResult)
                {
                    case PieceMovedResult moved when moved.PieceNumber == pieceNumber:
                        path.AddRange(moved.Path.Skip(1));
                        squares[pieceNumber] = path[path.Count - 1];
                        break;
                    case WatchfulHitResult watchfulHit:
                        hitByWatchful = true;
                        watcherName = NameOf(watchfulHit.WatchfulPieceNumber);
                        picture.tagMarks.Add(new MonsterTagMark(pieceNumber,
                            squares[watchfulHit.WatchfulPieceNumber], MonsterPreviewTagType.Watchful));
                        break;
                    case PieceAttackedResult attack:
                        attacked = true;
                        acts = true;
                        picture.arrowMarks.Add(new MonsterArrowMark(pieceNumber, squares[pieceNumber],
                            squares[attack.TargetPieceNumber], MonsterActType.Attack));
                        break;
                    case PieceDamagedResult damaged:
                        latest = AddContribution(pieceNumber, damaged.PieceNumber, false, damaged.Damage);
                        break;
                    case PieceHealedResult healed:
                        latest = AddContribution(pieceNumber, healed.PieceNumber, true, healed.HealthRestored);
                        break;
                    case PieceDefeatedResult defeated:
                        if (latest != null)
                            latest.Outcome = MonsterPreviewOutcome.Defeated;
                        if (defeated.PieceNumber == pieceNumber)
                            arrives = false;
                        break;
                    case EncounterEndedResult ended:
                        if (latest != null && ended.WinningSide == CombatSide.Player)
                            latest.Outcome = MonsterPreviewOutcome.Won;
                        break;
                }

                // A Watchful hit is told as soon as its damage, and its defeat if there is one, are known.
                if (hitByWatchful && !attacked && latest != null && latest.TargetPieceNumber == pieceNumber
                    && !latest.IsWatchful)
                {
                    latest.IsWatchful = true;
                    latest.WatcherName = watcherName;
                }
            }

            if (monsterPlan.MonsterActType == MonsterActType.Heal && arrives)
            {
                acts = true;
                picture.arrowMarks.Add(new MonsterArrowMark(pieceNumber, squares[pieceNumber],
                    squares[monsterPlan.TargetPieceNumber], MonsterActType.Heal));
            }

            picture.walkMarks.Add(new MonsterWalkMark(pieceNumber, path, turnNumber, arrives));

            if (isHeld)
                picture.tagMarks.Add(new MonsterTagMark(pieceNumber, path[0], MonsterPreviewTagType.Held));
            else if (path.Count == 1 && !acts && arrives)
                picture.tagMarks.Add(new MonsterTagMark(pieceNumber, path[0], MonsterPreviewTagType.Stays));

            if (pieceNumber != selectedPieceNumber)
                return;

            if (path.Count > 1)
                steps.Add(MonsterPreviewText.Walks(path.Count - 1));
            else
                steps.Add(isHeld ? MonsterPreviewText.CannotMove : MonsterPreviewText.StaysWhereItIs);
            foreach (var contribution in contributions.Where(contribution =>
                         contribution.SourcePieceNumber == pieceNumber))
                steps.Add(Describe(contribution));
            if (!acts && arrives)
                steps.Add(MonsterPreviewText.DoesNotAttack);
            picture.PlanDescription = new MonsterPlanDescription(MonsterPreviewText.Acts(turnNumber), steps,
                ReasonOf(monster));
        }

        private MonsterPreviewContribution AddContribution(int sourcePieceNumber, int targetPieceNumber,
            bool isHeal, int amount)
        {
            var contribution = new MonsterPreviewContribution
            {
                SourcePieceNumber = sourcePieceNumber,
                TargetPieceNumber = targetPieceNumber,
                Square = squares[targetPieceNumber],
                IsHeal = isHeal,
                Amount = amount
            };
            contributions.Add(contribution);
            return contribution;
        }

        private string Describe(MonsterPreviewContribution contribution)
        {
            if (contribution.IsWatchful)
                return MonsterPreviewText.HitByWatchful(contribution.WatcherName, contribution.Amount,
                    contribution.Outcome == MonsterPreviewOutcome.Defeated);
            var targetName = NameOf(contribution.TargetPieceNumber);
            return contribution.IsHeal
                ? MonsterPreviewText.Heals(targetName, contribution.Amount)
                : MonsterPreviewText.Attacks(targetName, contribution.Amount, contribution.Outcome);
        }

        private void AddWaitingMonsters(IReadOnlyList<MonsterTurnPreview> monsterTurnPreviews)
        {
            foreach (var monster in encounter.Pieces.OfType<MonsterPiece>()
                         .Where(piece => piece.Side == CombatSide.Player
                                         && monsterTurnPreviews.All(monsterTurnPreview =>
                                             monsterTurnPreview.MonsterPlan.PieceNumber != piece.PieceNumber)))
            {
                picture.tagMarks.Add(new MonsterTagMark(monster.PieceNumber, monster.Square,
                    MonsterPreviewTagType.NextRound));
                if (monster.PieceNumber == selectedPieceNumber)
                    picture.PlanDescription = new MonsterPlanDescription(MonsterPreviewText.NextRound,
                        new[] { MonsterPreviewText.WaitsForNextRound }, ReasonOf(monster));
            }
        }

        /// <summary>One total for each piece and square. A selected monster that adds to it shows its own share.</summary>
        private void AddAmounts()
        {
            foreach (var group in contributions.GroupBy(contribution =>
                         (contribution.TargetPieceNumber, contribution.Square, contribution.IsHeal)))
            {
                var ownShare = group.Where(contribution => contribution.SourcePieceNumber == selectedPieceNumber)
                    .ToList();
                var shown = ownShare.Count > 0 ? ownShare : group.ToList();
                picture.amountMarks.Add(new MonsterAmountMark(group.Key.Square, group.Key.IsHeal,
                    shown.Sum(contribution => contribution.Amount),
                    shown.Max(contribution => contribution.Outcome),
                    selectedPieceNumber != 0 && ownShare.Count == 0));
            }
        }

        private void Highlight()
        {
            if (selectedPieceNumber == 0)
                return;

            foreach (var walkMark in picture.walkMarks)
            {
                walkMark.IsSelected = walkMark.PieceNumber == selectedPieceNumber;
                walkMark.IsFaded = !walkMark.IsSelected;
            }

            foreach (var arrowMark in picture.arrowMarks)
            {
                arrowMark.IsSelected = arrowMark.PieceNumber == selectedPieceNumber;
                arrowMark.IsFaded = !arrowMark.IsSelected;
            }

            foreach (var tagMark in picture.tagMarks)
                tagMark.IsFaded = tagMark.PieceNumber != selectedPieceNumber;
        }

        private string ReasonOf(MonsterPiece monster)
        {
            if (encounter.FindPiece(monster.ChosenTargetPieceNumber) != null)
                return MonsterPreviewText.ToldToAttack(NameOf(monster.ChosenTargetPieceNumber));
            var behaviour = monster.Behaviour;
            return behaviour == null
                ? string.Empty
                : MonsterPreviewText.Behaviour(behaviour.displayName, behaviour.description);
        }

        private string NameOf(int pieceNumber) => PieceName.Of(encounter.FindPiece(pieceNumber));
    }
}
