using System.Collections.Generic;

namespace Game.Combat
{
    /// <summary>The current round and step, whose turn it is, and which monster acts next.</summary>
    public class TurnOrder
    {
        private readonly HashSet<int> monstersThatHadATurn = new HashSet<int>();

        internal TurnOrder()
        {
        }

        private TurnOrder(TurnOrder original)
        {
            Round = original.Round;
            TurnStep = original.TurnStep;
            ActivePieceNumber = original.ActivePieceNumber;
            HasMoved = original.HasMoved;
            HasAttacked = original.HasAttacked;
            monstersThatHadATurn.UnionWith(original.monstersThatHadATurn);
        }

        /// <summary>Counted from 1. 0 before the hero is placed.</summary>
        public int Round { get; private set; }

        public TurnStep TurnStep { get; private set; }

        /// <summary>The piece whose turn it is, or 0 when nobody's is.</summary>
        public int ActivePieceNumber { get; private set; }

        /// <summary>Whether the piece whose turn it is has used its move.</summary>
        public bool HasMoved { get; internal set; }

        /// <summary>Whether the piece whose turn it is has used its attack.</summary>
        public bool HasAttacked { get; internal set; }

        internal TurnOrder Copy() => new TurnOrder(this);

        /// <summary>Whether a monster has the turn now, or still gets one this round.</summary>
        internal bool CanStillActThisRound(MonsterPiece monsterPiece) => monsterPiece.CanActInRound(Round)
            && (monsterPiece.PieceNumber == ActivePieceNumber
                || !monstersThatHadATurn.Contains(monsterPiece.PieceNumber));

        /// <summary>Starts round 1 with the player's hero.</summary>
        internal void Start(Encounter encounter, List<CombatResult> combatResults)
        {
            Round = 1;
            TurnStep = TurnStep.PlayerHero;
            StartTurn(encounter, encounter.FindHero(CombatSide.Player), combatResults);
        }

        /// <summary>Ends the current turn and starts the next one, skipping steps that have nobody to act.</summary>
        internal void Advance(Encounter encounter, List<CombatResult> combatResults)
        {
            if (encounter.FindPiece(ActivePieceNumber) is MonsterPiece finishedMonster)
                finishedMonster.EndOwnTurn();

            while (true)
            {
                Piece nextPiece = TurnStep switch
                {
                    TurnStep.PlayerMonsters => NextMonster(encounter, CombatSide.Player),
                    TurnStep.EnemyMonsters => NextMonster(encounter, CombatSide.Enemy),
                    _ => null
                };
                if (nextPiece == null)
                {
                    MoveToNextStep();
                    if (TurnStep == TurnStep.PlayerHero)
                        nextPiece = encounter.FindHero(CombatSide.Player);
                    else if (TurnStep == TurnStep.EnemyHero)
                        nextPiece = encounter.FindHero(CombatSide.Enemy);
                    else
                        continue;
                }

                if (nextPiece == null)
                    continue;
                StartTurn(encounter, nextPiece, combatResults);
                return;
            }
        }

        /// <summary>Nobody's turn, for when the fight is over.</summary>
        internal void Stop() => ActivePieceNumber = 0;

        private void MoveToNextStep()
        {
            if (TurnStep == TurnStep.EnemyMonsters)
            {
                TurnStep = TurnStep.PlayerHero;
                Round++;
                monstersThatHadATurn.Clear();
            }
            else
            {
                TurnStep++;
            }
        }

        /// <summary>
        /// The fastest monster of a side that has not had a turn this round. On equal speed, the one placed first.
        /// A monster waits for the round after it is placed, unless it is Battle-Ready.
        /// </summary>
        private MonsterPiece NextMonster(Encounter encounter, CombatSide side)
        {
            MonsterPiece nextMonster = null;
            foreach (var piece in encounter.Pieces)
            {
                if (piece is MonsterPiece monsterPiece && monsterPiece.Side == side
                    && monsterPiece.CanActInRound(Round)
                    && !monstersThatHadATurn.Contains(monsterPiece.PieceNumber)
                    && (nextMonster == null || monsterPiece.Speed > nextMonster.Speed))
                    nextMonster = monsterPiece;
            }

            return nextMonster;
        }

        private void StartTurn(Encounter encounter, Piece piece, List<CombatResult> combatResults)
        {
            ActivePieceNumber = piece.PieceNumber;
            HasMoved = false;
            HasAttacked = false;
            if (piece is MonsterPiece)
                monstersThatHadATurn.Add(piece.PieceNumber);
            combatResults.Add(new TurnStartedResult(piece.PieceNumber, Round));
            if (piece is HeroPiece)
                encounter.BeginHeroTurn(piece.Side, combatResults);
        }
    }
}
