
namespace _3._Connected_Areas_in_a_Matrix
{
    internal class Program
    {
        private static int[,] matrix;
        private static int areas = 0;

        static void Main(string[] args)
        {
            int rows = int.Parse(Console.ReadLine());
            int cols = int.Parse(Console.ReadLine());

            matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                var chars = Console.ReadLine();
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = chars[j];
                }
            }

            FindPath(rows, cols);

            Console.WriteLine("Total areas found: " + areas);
        }

        private static void FindPath(int rows, int cols)
        {
            if(rows < 0 || rows >= matrix.GetLength(0) || cols < 0 
                || cols >= matrix.GetLength(1) || matrix[rows, cols] == 'v' || matrix[rows, cols] == '*')
            {
                return;
            }

            if (matrix[rows, cols] == '_')
            {
                areas++;
                matrix[rows, cols] = 'v';
            }
         

            FindPath(rows - 1, cols);
            FindPath(rows + 1, cols);
            FindPath(rows, cols - 1);
            FindPath(rows, cols + 1);
        }
    }
}
