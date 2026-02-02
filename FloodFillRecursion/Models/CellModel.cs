/*
 * Christopher Zion
 * CST - 250
 * 01/30/2026
 * Flood Fill Recursion
 * Activity 3
 */

namespace FloodFillRecursion.Models
{
    internal class CellModel
    {
        // Cell Model Properties
        public int Row { get; set; }
        public int Column { get; set; }
        public string Contents { get; set; }

        /// <summary>
        /// Parameterized constructor for CellModel
        /// </summary>
        /// <param name="row"></param>
        /// <param name="column"></param>
        /// <param name="contents"></param>
        public CellModel(int row, int col, string contents)
        {
            Row = row;
            Column = col;
            Contents = contents;
        }
    }
}
