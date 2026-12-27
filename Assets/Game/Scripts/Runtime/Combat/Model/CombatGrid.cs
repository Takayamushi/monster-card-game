using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>The squares of a fight and which piece is on each. Columns and rows are counted from 1.</summary>
    public class CombatGrid
    {
        private static readonly Vector2Int[] Sides =
        {
            new Vector2Int(0, 1), new Vector2Int(-1, 0), new Vector2Int(1, 0), new Vector2Int(0, -1)
        };

        private readonly Dictionary<Vector2Int, Piece> piecesBySquare = new Dictionary<Vector2Int, Piece>();

        public CombatGrid(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public int Width { get; }
        public int Height { get; }

        /// <summary>Steps along the sides between two squares, so a diagonal square is 2 away.</summary>
        public static int Distance(Vector2Int from, Vector2Int to) =>
            Math.Abs(from.x - to.x) + Math.Abs(from.y - to.y);

        public bool Contains(Vector2Int square) =>
            square.x >= 1 && square.x <= Width && square.y >= 1 && square.y <= Height;

        /// <summary>The piece on a square, or null.</summary>
        public Piece PieceAt(Vector2Int square) => piecesBySquare.TryGetValue(square, out var piece) ? piece : null;

        public bool IsFree(Vector2Int square) => Contains(square) && !piecesBySquare.ContainsKey(square);

        /// <summary>The squares that share a side with this one, always in the same order.</summary>
        public IEnumerable<Vector2Int> Neighbours(Vector2Int square)
        {
            foreach (var side in Sides)
            {
                var neighbour = square + side;
                if (Contains(neighbour))
                    yield return neighbour;
            }
        }

        internal void Add(Piece piece, Vector2Int square)
        {
            RequireFree(square);
            piece.Square = square;
            piecesBySquare.Add(square, piece);
        }

        internal void Move(Piece piece, Vector2Int square)
        {
            if (square == piece.Square)
                return;
            RequireFree(square);
            piecesBySquare.Remove(piece.Square);
            piece.Square = square;
            piecesBySquare.Add(square, piece);
        }

        internal void Remove(Piece piece) => piecesBySquare.Remove(piece.Square);

        private void RequireFree(Vector2Int square)
        {
            if (!IsFree(square))
                throw new InvalidOperationException($"Square {square} is outside the grid or taken.");
        }
    }
}
