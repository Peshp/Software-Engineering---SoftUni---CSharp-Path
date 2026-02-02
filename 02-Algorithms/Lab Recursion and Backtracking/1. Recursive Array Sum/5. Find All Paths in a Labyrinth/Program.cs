namespace _5._Find_All_Paths_in_a_Labyrinth
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());

            int[,] labyrinth = new int[a, b];

            for (int i = 0; i < a; i++)
            {
                string line = Console.ReadLine();
                for (int j = 0; j < b; j++)
                {
                    labyrinth[i, j] = line[j] == '*' ? -1 : 0;
                }
            }
        }
    }
}
