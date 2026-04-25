using static LSPExample.BadExample;
using static LSPExample.GoodExample;

namespace LSPExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========= BAD EXAMPLE =========");
            BadDemo.Run();
            Console.WriteLine();
            Console.WriteLine("========= GOOD EXAMPLE =========");
            GoodDemo.Run();
        }
    }
}
