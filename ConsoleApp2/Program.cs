
namespace Assignment2_2
{
    internal class Sum_Average
    {
        static void Main(string[] args)
        {
            Console.Write("How many numbers would you like to store in an array? ");
            int num = Convert.ToInt32(Console.ReadLine());

            Console.Write($"Input {num} elements in the array:  ");
            string[] input = Console.ReadLine().Split(' ');
            int[] numbers = new int[num];

            int sum = 0;
            for (int i = 0; i < num; i++)
            {
                numbers[i] = int.Parse(input[i]);
                sum += numbers[i];
            }

            
            Console.Write("Elements of the array: ");
            for (int i = 0; i < num; i++)
            {
                Console.Write(numbers[i] + " ");
            }
           
            double average = (double)sum / num;

            Console.WriteLine($"\nSum = {sum}");
            Console.WriteLine($"Average = {average:F3}");
        }
    }
}
