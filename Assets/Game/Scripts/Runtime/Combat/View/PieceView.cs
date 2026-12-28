using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>One piece on the board.</summary>
    public class PieceView : MonoBehaviour
    {
        private const string BaseColorProperty = "_BaseColor";
        private const float GreyBrightness = 0.75f;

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

        /// <summary>Puts the piece somewhere in the world, for playback. It can be between squares.</summary>
        internal void MoveTo(Vector3 position) => transform.position = position;

        internal void StandOn(Vector2Int square, Vector3 position)
        {
            Square = square;
            MoveTo(position);
        }

        /// <summary>Takes the colour out of the piece, for a defeat. The shared materials stay as they are.</summary>
        internal void TurnGrey() => TurnGrey(gameObject);

        /// <summary>The same for a shape that is not a piece, such as the preview's ghost.</summary>
        internal static void TurnGrey(GameObject shape)
        {
            var propertyBlock = new MaterialPropertyBlock();
            foreach (var meshRenderer in shape.GetComponentsInChildren<MeshRenderer>())
            {
                var grey = meshRenderer.sharedMaterial.color.grayscale * GreyBrightness;
                propertyBlock.SetColor(BaseColorProperty, new Color(grey, grey, grey));
                meshRenderer.SetPropertyBlock(propertyBlock);
            }
        }
    }
}
