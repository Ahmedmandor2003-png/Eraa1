namespace Eraa1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your favorite number then (1 _ 100) : ");
            int favNumber = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"No Realy!! {favNumber} is my favorite number too!");
            Console.ReadLine();

        }
    }
}
