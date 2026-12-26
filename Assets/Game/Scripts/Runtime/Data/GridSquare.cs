namespace Game.Data
{
    /// <summary>A square as written in the sheet, such as D6. Column and row count from 1; row 1 is the player's side.</summary>
    public readonly struct GridSquare
    {
        public readonly int Column;
        public readonly int Row;

        public GridSquare(int column, int row)
        {
            Column = column;
            Row = row;
        }

        public static bool TryParse(string text, out GridSquare square)
        {
            square = default;
            if (string.IsNullOrEmpty(text) || text.Length < 2 || text[0] < 'A' || text[0] > 'Z')
            {
                return false;
            }

            if (!int.TryParse(text.Substring(1), out int row) || row < 1)
            {
                return false;
            }

            square = new GridSquare(text[0] - 'A' + 1, row);
            return true;
        }
    }
}
