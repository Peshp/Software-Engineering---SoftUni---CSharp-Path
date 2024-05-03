using System.Dynamic;

namespace _7._Fibonacci
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> fibonacciNumbers = new List<int>();

            int n = int.Parse(Console.ReadLine());

            GetFibonacci(n, fibonacciNumbers);
        }

        private static void GetFibonacci(int n, List<int> fibonacciNumbers)
        {
            for (int i = 0; i < n; i++)
            {
                if (i == 0 || i == 1)
                {
                    fibonacciNumbers.Add(1);
                }
                else
                {
                    fibonacciNumbers.Add(fibonacciNumbers[i - 1] + fibonacciNumbers[i - 2]);
                }
            }

            Console.WriteLine(string.Join(" ", fibonacciNumbers));
        }
    }
}
