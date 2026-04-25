using System;
using System.Collections.Generic;
using System.Text;

namespace ISPExample
{
    public class BadExample
    {
        public interface IDocumentMachine
        {
            void Print();
            void Scan();
            void Fax();
        }

        public class Printer : IDocumentMachine
        {
            public void Print()
            {
                Console.WriteLine("Printer is printing document...");
            }
            public void Scan()
            {
                throw new NotImplementedException("This printer cannot scan.");
            }
            public void Fax()
            {
                throw new NotImplementedException("This printer cannot fax.");
            }
        }
        public class Scanner : IDocumentMachine
        {
            public void Print()
            {
                throw new NotImplementedException("This scanner cannot print.");
            }
            public void Scan()
            {
                Console.WriteLine("Scanner is scanning document...");
            }
            public void Fax()
            {
             throw new NotImplementedException("This printer cannot fax.");
            }
        }
        public class Fixer : IDocumentMachine
        {
            public void Print()
            {
                throw new NotImplementedException("This fixer cannot print.");

            }
            public void Scan()
            {
                throw new NotImplementedException("This printer cannot scan.");
            }
            public void Fax()
            {
                Console.WriteLine("Faxer is faxing document...");

            }
        }
        public static class BadDemo
        {
            public static void Run()
            {
                IDocumentMachine printer = new Printer();
                printer.Print();
                IDocumentMachine scanner = new Scanner();
                scanner.Scan();
                IDocumentMachine faxer = new Fixer();
                faxer.Fax();
            }
        }
    }
}
