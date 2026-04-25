using static ISPExample.BadExample;
using static ISPExample.GoodExample;

namespace ISPExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BAD EXAMPLE ===");
            BadDemo.Run();
            Console.WriteLine();

            Console.WriteLine("=== GOOD EXAMPLE ===");
            GoodDemo.Run();
        }
    }
}
