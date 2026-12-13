namespace davaleba14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 5, 8, 12 };
            var big = MyLinq.Where(numbers, x => x > 5);
            foreach (var item in big)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine(MyLinq.FirstOrDefault(numbers, x => x > 5));
            Console.WriteLine(MyLinq.Any(numbers, x => x > 5));
            Console.WriteLine(MyLinq.All(numbers, x => x > 5));
            Console.WriteLine(MyLinq.Count(numbers, x => x > 5));
        }
    }
}
