using System;
using System.Collections.Generic;
using System.Linq;

namespace ConnectFour
{
    public class GameState
    {
        // 6 rows × 7 columns = 42 cells
        private const int Rows = 6;
        private const int Cols = 7;

        // 0 = empty, 1 = player 1, 2 = player 2
        public int[] TheBoard { get; private set; } = new int[Rows * Cols];

        public enum WinState
        {
            No_Winner = 0,
            Player1_Wins = 1,
            Player2_Wins = 2,
            Tie = 3
        }

        // Determine whose turn it is (based on number of filled cells)
        public int PlayerTurn => TheBoard.Count(x => x != 0) % 2 + 1;

        // Number of turns taken
        public int CurrentTurn => TheBoard.Count(x => x != 0);

        // Reset the game board to all zeros
        public void ResetBoard()
        {
            TheBoard = new int[Rows * Cols];
        }

        // Drop a piece into the chosen column and return the exact index
        public int PlayPiece(byte column)
        {
            if (column < 0 || column >= Cols)
                throw new ArgumentException("Invalid column.");

            // Check from bottom row up for the first empty slot
            for (int row = Rows - 1; row >= 0; row--)
            {
                int index = row * Cols + column;
                if (TheBoard[index] == 0)
                {
                    TheBoard[index] = PlayerTurn;
                    return index; // ✅ Return exact board position (0–41)
                }
            }

            throw new ArgumentException("That column is full!");
        }

        // Check for winner (horizontal, vertical, diagonal)
        public WinState CheckForWin()
        {
            // Directions: right, down, diagonal down-right, diagonal down-left
            int[][] directions = new int[][]
            {
                new int[] {0, 1},  // → 
                new int[] {1, 0},  // ↓
                new int[] {1, 1},  // ↘
                new int[] {1, -1}  // ↙
            };

            for (int row = 0; row < Rows; row++)
            {
                for (int col = 0; col < Cols; col++)
                {
                    int player = TheBoard[row * Cols + col];
                    if (player == 0) continue;

                    foreach (var dir in directions)
                    {
                        int count = 1;
                        for (int step = 1; step < 4; step++)
                        {
                            int r = row + dir[0] * step;
                            int c = col + dir[1] * step;

                            if (r < 0 || r >= Rows || c < 0 || c >= Cols)
                                break;

                            if (TheBoard[r * Cols + c] == player)
                                count++;
                            else
                                break;
                        }

                        if (count >= 4)
                            return player == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                    }
                }
            }

            // Check for tie
            if (TheBoard.All(x => x != 0))
                return WinState.Tie;

            return WinState.No_Winner;
        }
    }
}
