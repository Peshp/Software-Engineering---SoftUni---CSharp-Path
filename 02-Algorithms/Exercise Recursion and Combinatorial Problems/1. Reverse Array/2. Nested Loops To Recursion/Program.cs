
namespace _2._Nested_Loops_To_Recursion
{
    internal class Program
    {
        private static int[] array;

        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());
            array = new int[n];

            Loops(0);
        }

        private static void Loops(int n)
        {
            if(n == array.Length)
            {
                Console.WriteLine(string.Join(" ", array));
                return;
            }

            for (int i = 1; i <= array.Length; i++)
            {
                array[n] = i;
                Loops(n + 1);
            }
        }
    }
}
