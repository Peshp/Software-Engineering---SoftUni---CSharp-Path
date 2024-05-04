

namespace _1._2_Permutations_without_Repetitions
{
    internal class Program
    {
        private static string[] abc;

        static void Main(string[] args)
        {
            abc = Console.ReadLine().Split(' ');

            Permute(0);
        }

        private static void Permute(int index)
        {
            if(index >= abc.Length)
            {
                Console.WriteLine(string.Join(" ", abc));
                return;
            }

            Permute(index + 1);

            for (int i = index + 1; i < abc.Length; i++)
            {
                Swap(index, i);
                Permute(index + 1);
                Swap(index, i); 
            }
        }

        private static void Swap(int first, int second)
        {      
            string temp = abc[first];
            abc[first] = abc[second];
            abc[second] = temp;
        }
    }
}
