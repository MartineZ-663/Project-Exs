namespace Project_Ex_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
                 
            Array.Reverse(arr);

            int countNonZero = arr.Count(x => x != 0);

            Console.WriteLine(countNonZero);
        }
    }
}
