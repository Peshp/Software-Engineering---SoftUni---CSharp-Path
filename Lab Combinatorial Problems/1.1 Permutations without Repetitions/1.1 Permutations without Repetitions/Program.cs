
namespace _1._1_Permutations_without_Repetitions
{
    internal class Program
    {
        private static string[] abc;
        private static string[] result;
        private static bool[] used;

        static void Main(string[] args)
        {
            abc = Console.ReadLine().Split(' ');
            result = new string[abc.Length];
            used = new bool[abc.Length];

            Permute(0);
        }

        private static void Permute(int index)
        {
            if(index >= abc.Length)
            {
                Console.WriteLine(string.Join(" ", result));
                return;
            }

            for (int i = 0; i < abc.Length; i++)
            {
                if (!used[i])
                {
                    used[i] = true;
                    result[index] = abc[i];
                    Permute(index + 1);
                    used[i] = false;
                }
            }
        }
    }
}
