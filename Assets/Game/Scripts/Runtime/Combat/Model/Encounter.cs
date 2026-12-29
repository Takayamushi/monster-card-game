using System;
using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;
using SharedEngine.Stats;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// A running fight. It only changes through <see cref="PerformAction"/>, and the same start with the same
    /// actions always gives the same results.
    /// </summary>
    public class Encounter
    {
        /// <summary>Pieces on the grid. New pieces have the highest number, so the list stays in number order.</summary>
        private readonly List<Piece> pieces = new List<Piece>();

        private readonly ShuffleRandom shuffleRandom;
        private readonly SideCards playerCards;
        private readonly SideCards enemyCards;

        private int lastPieceNumber;
        private int lastCardNumber;

        /// <summary>
        /// Starts a fight with the enemy pieces on their squares and the player's hero still to place. The enemy hero
        /// of a Leader Encounter has its own deck. A side without a deck has no cards. A monster limit replaces the
        /// Encounter's own, for both sides.
        /// </summary>
        public Encounter(EncounterDefinition encounterDefinition, GameSettings settings, DeckList playerDeck = null,
            int randomSeed = 0, int? monsterLimit = null)
        {
            playerDeck = playerDeck ?? DeckList.Empty;
            var enemyDeck = encounterDefinition.enemyDeck == null
                ? DeckList.Empty
                : DeckList.Of(encounterDefinition.enemyDeck);
            CheckDeck(playerDeck, settings, nameof(playerDeck));
            CheckDeck(enemyDeck, settings, nameof(encounterDefinition));

            Settings = settings;
            EncounterType = encounterDefinition.encounterType;
            TurnOrder = new TurnOrder();
            Grid = new CombatGrid(settings.gridWidth, settings.gridHeight);
            Phase = EncounterPhase.PlacingHero;
            MonsterLimit = monsterLimit ?? encounterDefinition.playerMonsterLimit;
            shuffleRandom = new ShuffleRandom(randomSeed);
            playerCards = DealCards(playerDeck);
            enemyCards = DealCards(enemyDeck);

            if (encounterDefinition.encounterType == EncounterType.Leader)
                AddHero(CombatSide.Enemy, encounterDefinition.enemyHeroStatSet, encounterDefinition.enemyHeroSquare);
            foreach (var encounterMonster in encounterDefinition.monsters)
                AddMonster(CombatSide.Enemy, encounterMonster.monster, encounterMonster.square);
        }

        private Encounter(Encounter original)
        {
            Settings = original.Settings;
            EncounterType = original.EncounterType;
            TurnOrder = original.TurnOrder.Copy();
            Grid = new CombatGrid(original.Grid.Width, original.Grid.Height);
            Phase = original.Phase;
            MonsterLimit = original.MonsterLimit;
            shuffleRandom = original.shuffleRandom.Copy();
            playerCards = original.playerCards.Copy();
            enemyCards = original.enemyCards.Copy();
            lastCardNumber = original.lastCardNumber;
            foreach (var piece in original.pieces)
                AddPiece(piece.Copy(), piece.Square);
            lastPieceNumber = original.lastPieceNumber;
        }

        /// <summary>Only read, and shared between copies of the fight.</summary>
        public GameSettings Settings { get; }

        public EncounterType EncounterType { get; }

        /// <summary>The most monsters each side can have on the grid.</summary>
        public int MonsterLimit { get; }

        public CombatGrid Grid { get; }
        public TurnOrder TurnOrder { get; }
        public EncounterPhase Phase { get; internal set; }
        public bool IsOver => Phase == EncounterPhase.Won || Phase == EncounterPhase.Lost;

        /// <summary>The pieces on the grid, in the order they were placed.</summary>
        public IReadOnlyList<Piece> Pieces => pieces.AsReadOnly();

        private int NextPieceNumber => lastPieceNumber + 1;

        /// <summary>The piece with this number, or null when it is not on the grid.</summary>
        public Piece FindPiece(int pieceNumber) => pieces.Find(piece => piece.PieceNumber == pieceNumber);

        /// <summary>The hero of a side, or null when it has none on the grid.</summary>
        public HeroPiece FindHero(CombatSide side) =>
            (HeroPiece)pieces.Find(piece => piece is HeroPiece && piece.Side == side);

        /// <summary>The cards of a side. The enemy of a Wild Encounter has none.</summary>
        public SideCards CardsOf(CombatSide side) => side == CombatSide.Player ? playerCards : enemyCards;

        /// <summary>How many monsters a side has on the grid.</summary>
        public int CountMonsters(CombatSide side) =>
            pieces.Count(piece => piece is MonsterPiece && piece.Side == side);

        /// <summary>The squares a piece could stop on if it moved from where it stands.</summary>
        public IReadOnlyList<Vector2Int> FindReachableSquares(int pieceNumber)
        {
            var piece = FindPiece(pieceNumber);
            return piece == null ? Array.Empty<Vector2Int>() : PathFinder.ReachableSquares(Grid, piece);
        }

        /// <summary>The numbers of the opponents within a piece's attack range, from where it stands.</summary>
        public IReadOnlyList<int> FindAttackTargets(int pieceNumber)
        {
            var targetPieceNumbers = new List<int>();
            var attacker = FindPiece(pieceNumber);
            if (attacker == null)
                return targetPieceNumbers;

            foreach (var piece in pieces)
            {
                if (piece.Side != attacker.Side
                    && CombatGrid.Distance(attacker.Square, piece.Square) <= attacker.AttackRange)
                    targetPieceNumbers.Add(piece.PieceNumber);
            }

            return targetPieceNumbers;
        }

        /// <summary>
        /// The shortest walk that brings a piece within its attack range of another, however many turns it takes. Both
        /// ends are included, so it is one square long when the target is in range already. Null when pieces block
        /// every way.
        /// </summary>
        public IReadOnlyList<Vector2Int> FindPathIntoRange(int pieceNumber, int targetPieceNumber)
        {
            var piece = FindPiece(pieceNumber);
            var target = FindPiece(targetPieceNumber);
            if (piece == null || target == null)
                return null;

            var walkMap = PathFinder.Explore(Grid, piece.Square, int.MaxValue);
            return walkMap.TryFindSquareNear(target.Square, piece.AttackRange, out var nearSquare)
                ? walkMap.PathTo(nearSquare)
                : null;
        }

        /// <summary>
        /// What each monster of the hero whose turn it is will do when that turn ends now, in the order they act.
        /// Changes nothing, and never tells what the other side will do.
        /// </summary>
        public IReadOnlyList<MonsterTurnPreview> PreviewMonsterTurns() => MonsterTurnPreviews.Create(this);

        /// <summary>What an action would do. Changes nothing.</summary>
        public ActionPreview PreviewAction(CombatAction combatAction) => ActionPreview.Create(this, combatAction);

        /// <summary>Why an action is not allowed now, or None. Changes nothing.</summary>
        public ActionRefusal CheckAction(CombatAction combatAction) =>
            IsOver ? ActionRefusal.EncounterOver : combatAction.Check(this);

        /// <summary>Whether a hero could play a card from hand on anything now, or why not. Changes nothing.</summary>
        public ActionRefusal CheckCard(int heroPieceNumber, int cardNumber) =>
            CardPlayCheck.Check(this, heroPieceNumber, cardNumber);

        /// <summary>Checks an action and performs it when it is allowed. A refused action changes nothing.</summary>
        public ActionReport PerformAction(CombatAction combatAction)
        {
            var actionRefusal = CheckAction(combatAction);
            if (actionRefusal != ActionRefusal.None)
                return new ActionReport(actionRefusal);

            var combatResults = new List<CombatResult>();
            combatAction.Perform(this, combatResults);
            return new ActionReport(combatResults);
        }

        /// <summary>A separate fight in the same state. Actions on it leave this one untouched.</summary>
        public Encounter Copy() => new Encounter(this);

        internal PiecePlacedResult AddHero(CombatSide side, StatSet heroStatSet, Vector2Int square) =>
            AddPiece(new HeroPiece(NextPieceNumber, side, heroStatSet), square);

        internal PiecePlacedResult AddMonster(CombatSide side, MonsterCard monsterCard, Vector2Int square,
            CardInstance cardInPlay = null) =>
            AddPiece(new MonsterPiece(NextPieceNumber, side, monsterCard, cardInPlay)
                { PlacedInRound = TurnOrder.Round }, square);

        /// <summary>A hero's turn begins: the hero's mana refills and its side draws.</summary>
        internal void BeginHeroTurn(CombatSide side, List<CombatResult> combatResults)
        {
            var sideCards = CardsOf(side);
            var hero = FindHero(side);
            hero.RefillMana(TurnOrder.Round);
            combatResults.Add(new ManaChangedResult(side, hero.Mana));
            for (var draw = 0; draw < Settings.cardsDrawnPerTurn; draw++)
            {
                var drawnCard = sideCards.Piles.Draw(shuffleRandom, out var discardPileShuffled);
                if (discardPileShuffled)
                    combatResults.Add(new DiscardPileShuffledResult(side));
                if (drawnCard != null)
                    combatResults.Add(new CardDrawnResult(side, drawnCard));
            }
        }

        /// <summary>What a hit does after block damage, which never lowers it below 1.</summary>
        internal static int DamageTaken(Piece target, int damage) =>
            damage > 0 ? Math.Max(1, damage - target.BlockedDamage) : 0;

        /// <summary>One hit on a piece. A defeated piece leaves the grid.</summary>
        internal void DamagePiece(Piece target, int damage, List<CombatResult> combatResults)
        {
            var damageTaken = DamageTaken(target, damage);
            target.Health = Math.Max(0, target.Health - damageTaken);
            ReportDamage(target, damageTaken, combatResults);
        }

        /// <summary>Tells of health already lost, and takes a defeated piece off the grid.</summary>
        internal void ReportDamage(Piece target, int damageTaken, List<CombatResult> combatResults)
        {
            combatResults.Add(new PieceDamagedResult(target.PieceNumber, damageTaken, target.Health));
            if (target.IsDefeated)
                DefeatPiece(target, combatResults);
        }

        internal void AttackPiece(Piece attacker, Piece target, List<CombatResult> combatResults)
        {
            combatResults.Add(new PieceAttackedResult(attacker.PieceNumber, target.PieceNumber));
            DamagePiece(target, attacker.AttackDamage, combatResults);
        }

        internal void DiscardCard(CombatSide side, CardInstance card, List<CombatResult> combatResults)
        {
            CardsOf(side).Piles.Discard(card);
            combatResults.Add(new CardDiscardedResult(side, card));
        }

        /// <summary>Why a hero cannot be commanded now, or None.</summary>
        internal ActionRefusal CheckHeroTurn(int pieceNumber)
        {
            if (Phase == EncounterPhase.PlacingHero)
                return ActionRefusal.HeroNotPlaced;
            var piece = FindPiece(pieceNumber);
            if (piece == null)
                return ActionRefusal.PieceNotOnGrid;
            if (TurnOrder.ActivePieceNumber != pieceNumber)
                return ActionRefusal.NotThisPiecesTurn;
            return piece is HeroPiece ? ActionRefusal.None : ActionRefusal.PieceActsOnItsOwn;
        }

        /// <summary>Takes a defeated piece off the grid, and ends the fight if that decides it.</summary>
        internal void DefeatPiece(Piece piece, List<CombatResult> combatResults)
        {
            RemovePiece(piece);
            foreach (var equipmentCard in piece.Equipment)
                DiscardCard(piece.Side, equipmentCard, combatResults);
            if (piece is MonsterPiece monsterPiece && monsterPiece.CardInPlay != null)
                DiscardCard(piece.Side, monsterPiece.CardInPlay, combatResults);
            combatResults.Add(new PieceDefeatedResult(piece.PieceNumber, piece.Side, piece.Square));

            Phase = EncounterOutcome.Decide(this);
            if (!IsOver)
                return;
            TurnOrder.Stop();
            combatResults.Add(new EncounterEndedResult(
                Phase == EncounterPhase.Won ? CombatSide.Player : CombatSide.Enemy));
        }

        /// <summary>Takes a piece off the grid. Its number is not used again.</summary>
        internal void RemovePiece(Piece piece)
        {
            Grid.Remove(piece);
            pieces.Remove(piece);
        }

        private List<CardInstance> CreateCards(IEnumerable<CardDefinition> cards) =>
            cards.Select(card => new CardInstance(++lastCardNumber, card)).ToList();

        /// <summary>Takes one copy of a card out of a list. Null when the list has none.</summary>
        private static CardInstance TakeCard(List<CardInstance> cards, CardDefinition card)
        {
            var taken = cards.Find(cardInstance => cardInstance.Card == card);
            if (taken != null)
                cards.Remove(taken);
            return taken;
        }

        private static void CheckDeck(DeckList deckList, GameSettings settings, string parameterName)
        {
            if (deckList == DeckList.Empty)
                return;
            var deckProblem = DeckRules.Check(deckList, settings);
            if (deckProblem != DeckProblem.None)
                throw new ArgumentException($"The deck is not allowed: {deckProblem}.", parameterName);
        }

        private SideCards DealCards(DeckList deckList)
        {
            var restOfDeck = CreateCards(deckList.Cards);
            var startingHand = deckList.StartingHand.Select(card => TakeCard(restOfDeck, card)).ToList();
            return new SideCards(new CardPiles(startingHand, restOfDeck, shuffleRandom));
        }

        private PiecePlacedResult AddPiece(Piece piece, Vector2Int square)
        {
            Grid.Add(piece, square);
            pieces.Add(piece);
            lastPieceNumber = piece.PieceNumber;
            return new PiecePlacedResult(piece.PieceNumber, piece.Side, square);
        }
    }
}
