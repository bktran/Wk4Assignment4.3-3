namespace Wk4Assignment4._3_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input number of elements to be stored in the array: ");
            int size = int.Parse(Console.ReadLine());
            Console.WriteLine($"Input {size} elements in the array");

            int[] nums = new int[size];
            for (int i = 0; i < size; i++)
            {
                nums[i] = int.Parse(Console.ReadLine());
            }

            Dictionary<int, int> frequency = new Dictionary<int, int>();
            foreach (int num in nums)
            {
                if (!frequency.ContainsKey(num))
                {
                    frequency.Add(num, 1);
                }
                else
                { 
                    frequency[num]++;
                }
            }

            Console.WriteLine("The unique elements found in the array are: ");
            List<int> list = new List<int>();
            foreach (var key in frequency.Keys)
            {
                if (frequency[key] == 1)
                { 
                  list.Add(key);  
                }
            }

            foreach (var value in list)
            {
                Console.Write($"{value} ");
            }
        }
    }
}
