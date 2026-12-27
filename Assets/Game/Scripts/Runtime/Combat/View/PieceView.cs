using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>One piece on the board.</summary>
    public class PieceView : MonoBehaviour
    {
        public int PieceNumber { get; private set; }
        public CombatSide Side { get; private set; }
        public Vector2Int Square { get; private set; }

        internal static PieceView Create(Transform parent, Piece piece, Vector3 position,
            PlainShapeBuilder plainShapeBuilder)
        {
            var monsterPiece = piece as MonsterPiece;
            var pieceObject = new GameObject(monsterPiece == null
                ? $"{piece.Side} hero"
                : $"{piece.Side} {monsterPiece.MonsterCard.displayName}");
            pieceObject.transform.SetParent(parent, false);
            // Each side faces the other.
            pieceObject.transform.SetPositionAndRotation(position,
                Quaternion.Euler(0f, piece.Side == CombatSide.Player ? 0f : 180f, 0f));

            plainShapeBuilder.BuildBase(pieceObject.transform, piece.Side);
            if (monsterPiece == null)
                plainShapeBuilder.BuildHero(pieceObject.transform, piece.Side);
            else
                plainShapeBuilder.BuildMonster(pieceObject.transform, monsterPiece.MonsterCard.id);

            var pieceView = pieceObject.AddComponent<PieceView>();
            pieceView.PieceNumber = piece.PieceNumber;
            pieceView.Side = piece.Side;
            pieceView.Square = piece.Square;
            return pieceView;
        }
    }
}
