using static DIPExample.BadExample;
using static DIPExample.GoodExample;

namespace DIPExample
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
