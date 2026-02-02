

namespace _6._Queens_Puzzle
{
    internal class Program
    {
        private static HashSet<int> attackedRows = new HashSet<int>();
        private static HashSet<int> attackedCols = new HashSet<int>();
        private static HashSet<int> attackedLeftDiagonals = new HashSet<int>();
        private static HashSet<int> attackedRightDiagonals = new HashSet<int>();

        static void Main(string[] args)
        {
            char[,] board = new char[8, 8];
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                    board[i, j] = '-';
            }

            PutQueens(board, 0);
        }

        private static void PutQueens(char[,] board, int rows)
        {
            if(rows >= board.GetLength(1))
            {
                PrintBoard(board);
                return;
            }
            else
            {
                for (int cols = 0; cols < 8; cols++)
                {
                    if(CanPutQueen(rows, cols))
                    {
                        attackedRows.Add(rows);
                        attackedCols.Add(cols);
                        attackedLeftDiagonals.Add(cols - rows);
                        attackedRightDiagonals.Add(cols + rows);
                        board[rows, cols] = '*';

                        PutQueens(board, rows + 1);

                        attackedRows.Remove(rows);
                        attackedCols.Remove(cols);
                        attackedLeftDiagonals.Remove(cols - rows);
                        attackedRightDiagonals.Remove(cols + rows);
                        board[rows, cols] = '-';
                    }
                }
            }
        }

        private static void PrintBoard(char[,] board)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                    Console.Write(board[i, j]);
                Console.WriteLine();
            }
        }

        private static bool CanPutQueen(int rows, int cols)
        {
            return !attackedRows.Contains(rows) && !attackedCols.Contains(cols) &&
                !attackedLeftDiagonals.Contains(cols - rows) && !attackedRightDiagonals.Contains(cols + rows);
        }
    }
}
