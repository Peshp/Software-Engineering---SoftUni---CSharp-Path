
namespace _1._Reverse_Array
{
    internal class Program
    {
        private static int[] array;

        static void Main(string[] args)
        {
            array = Console.ReadLine().Split().Select(int.Parse).ToArray();

            Reverse(0, 1);       
        }

        private static void Reverse(int index, int index2)
        {
            if(index == array.Length / 2)
            {
                Console.WriteLine(string.Join(" ", array));
                return;
            }

            int temp = array[index];
            array[index] = array[array.Length - index2];
            array[array.Length - index2] = temp;

            Reverse(index + 1, index2 + 1);
        }
    }
}
