1:  لأن نتيجة x + y بتساوي 30 اللي هي 10  +  20، C دي بتديني رمز  العملة اللي هي علامة الدولار
2: فايدتها بتعرض الفلوس بشكل احترافي من غير ما تكتب الرموز والكسور يدويا، وده بيساعدني لما باجي أكتب المرتبات.


namespace TaskReserch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int X = 40;
            int Y = 20;


            Console.WriteLine($"Equation: {X} + {Y} = {X + Y:C}");
            Console.ReadLine();
        }
    }
}
-------In Terminal---------
Equation: 40 + 20 = $60.00
