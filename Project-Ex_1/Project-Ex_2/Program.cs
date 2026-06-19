namespace Project_Ex_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] grades = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();
                                
            double average = grades.Average();

            var closeToAverage = grades.Select((grade, index) => new { Grade = grade, Number = index + 1 }).Where(x => Math.Abs(x.Grade - average) <= 0.5).ToList();

            Console.WriteLine(string.Join(", ", closeToAverage.Select(x => x.Number)));
        }
    }
}
