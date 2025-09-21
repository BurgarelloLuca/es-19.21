namespace es_19._21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            Random rand = new Random();
            for (int i = 0; i < 10; i++)
            {
                numbers.Add(rand.Next(1, 101));
            }
            foreach (var number in numbers)
            {
                Console.WriteLine(number);
            }
            Console.WriteLine("--------------");
            for (int i = 9;i >= 0; i--)
            {
                Console.WriteLine(numbers[i]);
            }

        }
    }
}
