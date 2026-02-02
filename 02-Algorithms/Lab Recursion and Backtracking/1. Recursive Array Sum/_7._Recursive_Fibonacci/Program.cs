namespace _7._Recursive_Fibonacci
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> fibonacciNumbers = new List<int>();

            int n = int.Parse(Console.ReadLine());

            GetFibonacci(n, 0, fibonacciNumbers);
        }

        private static void GetFibonacci(int n, int i, List<int> fibonacciNumbers)
        {
            if(n == 0)
            {
                Console.WriteLine(string.Join(" ", fibonacciNumbers));
                return;
            }

            if (i == 0 || i == 1)
            {
                fibonacciNumbers.Add(1);
            }
            else
            {
                fibonacciNumbers.Add(fibonacciNumbers[i - 1] + fibonacciNumbers[i - 2]);
            }

            GetFibonacci(n - 1, i, fibonacciNumbers);
        }
    }
}
