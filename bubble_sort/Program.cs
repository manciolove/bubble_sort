namespace bubble_sort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 1, 5, 3, 10, 23, 2 };
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array.Length - 1 - i ; j++)
                {
                    int c = 0;
                    if (array[j] > array[j + 1])
                    {
                        c = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = c;
                    }
                }
            }
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write("[" + array[i] + "]");
            }
            
        }
    }
}
