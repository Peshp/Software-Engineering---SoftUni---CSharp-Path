namespace _5.Find_All_Paths_in_a_Labyrinth
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cols = int.Parse(Console.ReadLine());
            int rows = int.Parse(Console.ReadLine());

            char[,] labyrinth = new char[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string line = Console.ReadLine();
                for (int j = 0; j < cols; j++)
                {
                    labyrinth[i, j] = line[j];
                }
            }

            FindPaths(labyrinth, 0, 0, new List<string>(), string.Empty);
        }

        private static void FindPaths(char[,] arr, int rows, int cols, List<string> path, string direction)
        {
            if(rows < 0 || cols < 0 || rows >= arr.GetLength(0) || cols >= arr.GetLength(1) || 
                arr[rows, cols] == 'V' || arr[rows, cols] == '*')
            {
                return;
            }

            if (arr[rows, cols] == 'e')
            {
                path.Add(direction);
                Console.WriteLine(string.Join(string.Empty, path));
                path.RemoveAt(path.Count - 1);
                return;
            }

            arr[rows, cols] = 'V';
            path.Add(direction);

            FindPaths(arr, rows - 1, cols, path, "U"); // UP
            FindPaths(arr, rows + 1, cols, path, "D"); // DOWN
            FindPaths(arr, rows, cols - 1, path, "L"); // LEFT
            FindPaths(arr, rows, cols + 1, path, "R"); // RIGHT

            arr[rows, cols] = '-';
            path.RemoveAt(path.Count - 1);
        }
    }
}
