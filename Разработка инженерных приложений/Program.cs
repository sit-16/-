namespace Разработка_инженерных_приложений
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.TryParse(Console.ReadLine(), out n)?n:0;
            string[] array = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int max = Convert.ToInt32(array[0]);
            foreach (var st in array)
            { 
                int num = Convert.ToInt32(st);
                if (num % 4 == 0 && num > max) max = num;
            }
            Console.WriteLine(max);
        }
    }
}
