namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello , im eslam im work to carpet cleaning service");
            Console.WriteLine(" $25 per small\n $35 per large");
            
            Console.Write("Enter the number of small carpets: ");
            int small = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the number of large carpets: ");
            int large = Convert.ToInt32(Console.ReadLine());
            int cost = (small * 25) + (large * 35);
            Console.WriteLine($"Total price is : ${cost}");
            double tax = cost * 0.06;
            Console.WriteLine($"Tax is : ${tax}");
            double total = cost + tax;
            Console.WriteLine($"Total price is : ${total}");
            Console.ReadLine();
        }
    }
}
