namespace Project_Ex_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] grades = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(double.Parse).ToArray();

            while (true)
            {
                Console.Write("Искаш ли да променяш оценки? (Y/N): ");
                string answer = Console.ReadLine();

                if (answer == "N")
                    break;

                if (answer == "Y")
                {
                    Console.Write("На кой номер ученик? ");
                    int number = int.Parse(Console.ReadLine());

                    double oldGrade = grades[number - 1];

                    Console.Write("Въведи новата оценка: ");
                    double newGrade = double.Parse(Console.ReadLine());

                    grades[number - 1] = newGrade;

                    Console.WriteLine("Стара оценка: " + oldGrade);
                    Console.WriteLine("Нова оценка: " + newGrade);
                }
            }
        }
    }
}
