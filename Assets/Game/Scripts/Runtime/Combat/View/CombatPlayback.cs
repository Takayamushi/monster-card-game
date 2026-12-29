using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>
    /// Animates the results of one action in order. Durations are at normal speed. It holds no rules: what happened,
    /// and every number, comes from the results.
    /// </summary>
    internal class CombatPlayback
    {
        private const float WalkSecondsPerSquare = 0.25f;
        private const float PushSecondsPerSquare = 0.12f;
        private const float JumpSeconds = 0.5f;
        private const float JumpHeight = 2.5f;
        private const float LungeSeconds = 0.2f;
        private const float LungeShare = 0.5f;
        private const float DamageSeconds = 0.6f;
        private const float ShakeDistance = 0.15f;
        private const float ShakeCount = 3f;
        private const float HealSeconds = 0.8f;
        private const float DefeatSeconds = 0.9f;
        private const float DefeatWordShare = 0.35f;
        private const float SinkDepth = 2f;
        private const float PlaceSeconds = 0.4f;
        private const float PlaceHeight = 3f;

        private readonly CombatView combatView;

        /// <summary>The piece that lunged and has still to step back, or null.</summary>
        private PieceView lungingPiece;

        private Vector3 lungeStart;
        private EffectLabelView watchfulLabel;

        internal CombatPlayback(CombatView combatView)
        {
            this.combatView = combatView;
        }

        internal IEnumerator Play(Encounter encounter, IReadOnlyList<CombatResult> combatResults)
        {
            foreach (var combatResult in combatResults)
            {
                var animation = Animate(encounter, combatResult);
                if (animation != null)
                    yield return animation;
            }

            // Changes without their own animation, such as equipment that adds health.
            foreach (var piece in encounter.Pieces)
                combatView.FindBadgeView(piece.PieceNumber)?.SetHealth(piece.Health);
            combatView.SortBadges();
        }

        private IEnumerator Animate(Encounter encounter, CombatResult combatResult)
        {
            switch (combatResult)
            {
                case PieceMovedResult moved:
                    return FollowPath(moved.PieceNumber, moved.Path, WalkSecondsPerSquare);
                case PiecePushedResult pushed:
                    return FollowPath(pushed.PieceNumber, pushed.Path, PushSecondsPerSquare);
                case PieceJumpedResult jumped:
                    return Jump(jumped);
                case PieceAttackedResult attacked:
                    return Lunge(attacked.AttackerPieceNumber, attacked.TargetPieceNumber);
                case WatchfulHitResult watchfulHit:
                    return WatchfulHit(watchfulHit);
                case PieceDamagedResult damaged:
                    return Damage(damaged);
                case PieceHealedResult healed:
                    return Heal(healed);
                case PieceDefeatedResult defeated:
                    return Defeat(defeated.PieceNumber);
                case PiecePlacedResult placed:
                    return Place(encounter.FindPiece(placed.PieceNumber));
                default:
                    return null;
            }
        }

        private IEnumerator FollowPath(int pieceNumber, IReadOnlyList<Vector2Int> path, float secondsPerSquare)
        {
            var pieceView = combatView.FindPieceView(pieceNumber);
            if (pieceView == null)
                yield break;

            for (var step = 1; step < path.Count; step++)
            {
                var from = combatView.SquareCentre(path[step - 1]);
                var to = combatView.SquareCentre(path[step]);
                yield return Tween(secondsPerSquare, share => pieceView.MoveTo(Vector3.Lerp(from, to, share)));
                pieceView.StandOn(path[step], to);
                combatView.SortBadges();
            }
        }

        private IEnumerator Jump(PieceJumpedResult jumped)
        {
            var pieceView = combatView.FindPieceView(jumped.PieceNumber);
            if (pieceView == null)
                yield break;

            var from = combatView.SquareCentre(jumped.From);
            var to = combatView.SquareCentre(jumped.To);
            yield return Tween(JumpSeconds, share => pieceView.MoveTo(
                Vector3.Lerp(from, to, share) + Vector3.up * (Mathf.Sin(share * Mathf.PI) * JumpHeight)));
            pieceView.StandOn(jumped.To, to);
            combatView.SortBadges();
        }

        /// <summary>Steps towards the target. The damage that follows brings the attacker back.</summary>
        private IEnumerator Lunge(int attackerPieceNumber, int targetPieceNumber)
        {
            var attacker = combatView.FindPieceView(attackerPieceNumber);
            var target = combatView.FindPieceView(targetPieceNumber);
            if (attacker == null || target == null)
                yield break;

            lungingPiece = attacker;
            lungeStart = attacker.transform.position;
            var lungeEnd = Vector3.Lerp(lungeStart, target.transform.position, LungeShare);
            yield return Tween(LungeSeconds,
                share => attacker.MoveTo(Vector3.Lerp(lungeStart, lungeEnd, share)));
        }

        private IEnumerator WatchfulHit(WatchfulHitResult watchfulHit)
        {
            var watcher = combatView.FindPieceView(watchfulHit.WatchfulPieceNumber);
            if (watcher != null)
                watchfulLabel = combatView.AddEffectLabel(EffectLabelKind.Watchful, watcher);
            yield return Lunge(watchfulHit.WatchfulPieceNumber, watchfulHit.TargetPieceNumber);
        }

        private IEnumerator Damage(PieceDamagedResult damaged)
        {
            var target = combatView.FindPieceView(damaged.PieceNumber);
            if (target == null)
                yield break;

            combatView.FindBadgeView(damaged.PieceNumber)?.SetHealth(damaged.HealthLeft);
            var label = combatView.AddEffectLabel(EffectLabelKind.Damage, target);
            label.ShowAmount(-damaged.Damage);

            var attacker = lungingPiece;
            var lungeEnd = attacker == null ? Vector3.zero : attacker.transform.position;
            var watcherLabel = watchfulLabel;
            var targetPosition = target.transform.position;
            yield return Tween(DamageSeconds, share =>
            {
                var shake = Mathf.Sin(share * ShakeCount * 2f * Mathf.PI) * ShakeDistance * (1f - share);
                target.MoveTo(targetPosition + Vector3.right * shake);
                label.Drift(share);
                watcherLabel?.Drift(share);
                if (attacker != null)
                    attacker.MoveTo(Vector3.Lerp(lungeEnd, lungeStart,
                        Mathf.Clamp01(share * DamageSeconds / LungeSeconds)));
            });

            combatView.RemoveEffectLabel(label);
            if (watcherLabel != null)
                combatView.RemoveEffectLabel(watcherLabel);
            watchfulLabel = null;
            lungingPiece = null;
        }

        private IEnumerator Heal(PieceHealedResult healed)
        {
            var pieceView = combatView.FindPieceView(healed.PieceNumber);
            if (pieceView == null)
                yield break;

            combatView.FindBadgeView(healed.PieceNumber)?.SetHealth(healed.Health);
            var label = combatView.AddEffectLabel(EffectLabelKind.Heal, pieceView);
            label.ShowAmount(healed.HealthRestored);
            yield return Tween(HealSeconds, label.Drift);
            combatView.RemoveEffectLabel(label);
        }

        private IEnumerator Defeat(int pieceNumber)
        {
            var pieceView = combatView.FindPieceView(pieceNumber);
            if (pieceView == null)
                yield break;

            combatView.RemoveBadge(pieceNumber);
            var label = combatView.AddEffectLabel(EffectLabelKind.Defeated, pieceView);
            var start = pieceView.transform.position;
            pieceView.TurnGrey();
            yield return Tween(DefeatSeconds, share =>
            {
                var sinking = Mathf.InverseLerp(DefeatWordShare, 1f, share);
                pieceView.MoveTo(start + Vector3.down * (sinking * SinkDepth));
                label.Drift(share);
            });
            combatView.RemoveEffectLabel(label);
            combatView.RemovePiece(pieceNumber);
        }

        /// <summary>A piece that has already left the fight again is not shown.</summary>
        private IEnumerator Place(Piece piece)
        {
            if (piece == null || combatView.FindPieceView(piece.PieceNumber) != null)
                yield break;

            var pieceView = combatView.AddPiece(piece);
            var end = pieceView.transform.position;
            var start = end + Vector3.up * PlaceHeight;
            yield return Tween(PlaceSeconds, share => pieceView.MoveTo(Vector3.Lerp(start, end, share * share)));
            combatView.SortBadges();
        }

        /// <summary>Calls back every frame with how far along it is, from 0 to 1, and always ends on 1.</summary>
        private IEnumerator Tween(float seconds, Action<float> apply)
        {
            // Counted in seconds at normal speed, so that a change of speed applies at once.
            var elapsed = 0f;
            while (elapsed < seconds)
            {
                apply(elapsed / seconds);
                yield return null;
                if (!combatView.IsPlaybackPaused)
                    elapsed += Time.deltaTime * combatView.ActualPlaybackSpeed;
            }

            apply(1f);
        }
    }
}
