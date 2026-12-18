namespace davaleba_15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 10, 20, 30 };
            List<int> list = new List<int> { 10, 20, 30 };

            CollectionHelper.PrintReverse(arr);
            CollectionHelper.PrintReverse(list);
            Console.WriteLine(CollectionHelper.GetFirstElement(arr));
            Console.WriteLine(CollectionHelper.GetLastElement(list));
            Console.WriteLine(CollectionHelper.ContainsElement(arr, 20));
            Console.WriteLine(CollectionHelper.CountElements(list));
            Console.WriteLine(CollectionHelper.FindIndex(arr, 20));
            Console.WriteLine(CollectionHelper.FindIndex(list, 99));
        }
    }
}
