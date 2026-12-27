using System;
using Game.Combat;
using Game.Data;
using Game.Enemy;

namespace Game.Simulation
{
    /// <summary>Plays a fight from start to end without a scene. The planner decides for both heroes.</summary>
    public class FightSimulator
    {
        private const int ActionLimit = 5000;

        private readonly EncounterDefinition encounterDefinition;
        private readonly GameSettings settings;
        private readonly int roundLimit;

        public FightSimulator(EncounterDefinition encounterDefinition, GameSettings settings, int roundLimit)
        {
            this.encounterDefinition = encounterDefinition;
            this.settings = settings;
            this.roundLimit = roundLimit;
        }

        public FightOutcome Play(FightSetup fightSetup)
        {
            var outcome = new FightOutcome();
            var encounter = new Encounter(encounterDefinition, settings, fightSetup.PlayerDeck, fightSetup.RandomSeed);
            if (!encounter.PerformAction(new PlaceHeroAction(fightSetup.PlayerHeroSquare)).IsAllowed)
            {
                outcome.HadRefusedAction = true;
                return outcome;
            }

            var placementRandom = new Random(fightSetup.RandomSeed);
            for (var actionCount = 0;
                 actionCount < ActionLimit && !encounter.IsOver && encounter.TurnOrder.Round <= roundLimit;
                 actionCount++)
            {
                var piece = encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber);
                var isRival = piece.Side == CombatSide.Enemy;
                var combatAction = piece is HeroPiece
                    ? HeroPlanner.ChooseNextAction(encounter,
                        isRival ? fightSetup.RivalAiTemplate : fightSetup.PlayerAiTemplate)
                    : new TakeMonsterTurnAction();

                if (!isRival && fightSetup.PlayerPlacesAtRandom && combatAction is PlayMonsterAction playMonsterAction)
                    combatAction = RandomMonsterPlacement.Move(encounter, playMonsterAction, placementRandom);

                var cardName = isRival && combatAction is PlayCardAction playCardAction
                    ? encounter.CardsOf(piece.Side).Piles.FindInHand(playCardAction.CardNumber).Card.displayName
                    : null;

                if (!encounter.PerformAction(combatAction).IsAllowed)
                {
                    outcome.HadRefusedAction = true;
                    break;
                }

                if (cardName != null)
                    outcome.CardsPlayedByRival.Add(cardName);
            }

            outcome.HasEnded = encounter.IsOver;
            outcome.RivalWon = encounter.Phase == EncounterPhase.Lost;
            outcome.LastRound = encounter.TurnOrder.Round;
            return outcome;
        }
    }
}
