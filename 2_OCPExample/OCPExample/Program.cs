using static OCPExample.BadExample;
using static OCPExample.GoodExample;

namespace OCPExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Bad Example ===");
            BadDemo.Run();
            Console.WriteLine();
            Console.WriteLine("=== Good Example ===");
            GoodDemo.Run();
        }
    }
}
