using System;
using System.Collections.Generic;
using System.Text;

namespace ISPExample
{
    public class GoodExample
    {
        public interface IPrinter
        {
            void Print();
        }
        public interface IScanner
        {
            void Scan();
        }
        public interface IFax
        {
            void Fax();
        }

        public interface IMultiFunctionMachine : IPrinter, IScanner, IFax
        {
        }
        public class Printer : IPrinter
        {
            public void Print()
            {
                Console.WriteLine("Printer is printing document...");
            }
        }
        public class Scanner : IScanner
        {
            public void Scan()
            {
                Console.WriteLine("Scanner is scanning document...");
            }
        }
        public class Faxer : IFax
        {
            public void Fax()
            {
                Console.WriteLine("Faxer is faxing document...");
            }
        }

        public class OfficeMachine : IMultiFunctionMachine
        {
            private readonly IPrinter _printer;
            private readonly IScanner _scanner;
            private readonly IFax _fax;
            public OfficeMachine(IPrinter printer, IScanner scanner, IFax fax)
            {
                _printer = printer;
                _scanner = scanner;
                _fax = fax;
            }
            public void Print()
            {
                _printer.Print();
            }
            public void Scan()
            {
                _scanner.Scan();
            }
            public void Fax()
            {
                _fax.Fax();
            }
        }

        public static class GoodDemo
        {
            public static void Run()
            {
                IPrinter printer = new Printer();
                printer.Print();
                IScanner scanner = new Scanner();
                scanner.Scan();
                IFax faxer = new Faxer();
                faxer.Fax();
                OfficeMachine officeMachine = new OfficeMachine(printer, scanner, faxer);
                Console.WriteLine("=== IMultiFunctionMachine ===");
                officeMachine.Print();
                officeMachine.Scan();
                officeMachine.Fax();
            }
        }

    }
}
