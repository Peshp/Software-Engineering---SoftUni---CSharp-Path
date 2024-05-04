namespace _2._Permutations_with_Repetitions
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
            if (index >= abc.Length)
            {
                Console.WriteLine(string.Join(" ", abc));
                return;
            }

            Permute(index + 1);

            var used = new HashSet<string> { abc[index] };

            for (int i = index + 1; i < abc.Length; i++)
            {
                if (!used.Contains(abc[i]))
                {
                    Swap(index, i);
                    Permute(index + 1);
                    Swap(index, i);

                    used.Add(abc[i]);
                }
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
