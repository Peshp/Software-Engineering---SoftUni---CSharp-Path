
namespace _01._Binary_search
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int num = int.Parse(Console.ReadLine());        

            BinarySearch(num, arr, 0);
        }

        private static void BinarySearch(int num, int[] arr, int i)
        {
            if (arr[i] > num)
            {
                BinarySearch(num, arr, i - 1);
            }
            else if (arr[i] < num)
            {
                BinarySearch(num, arr, i + 1);
            }
            else
            {
                Console.WriteLine($"index if {num} is {i}");
                return;
            }
        }
    }
}
