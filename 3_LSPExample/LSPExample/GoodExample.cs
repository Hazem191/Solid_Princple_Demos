using System;
using System.Collections.Generic;
using System.Text;

namespace LSPExample
{
    public class GoodExample
    {
        public interface IShape
        {
            double GetArea();
        }
        public class Rectangle : IShape
        {
            public double Width { get; set; }
            public double Height { get; set; }
            public double GetArea()
            {
                return Width * Height;
            }
        }
        public class Square : IShape
        {
            public double Side { get; set; }
            public double GetArea()
            {
                return Side * Side;
            }
        }
        public static class GoodDemo
        {
            public static void Run()
            {
                IShape rectangle = new Rectangle { Width = 5, Height = 10 };
                Console.WriteLine($"Rectangle Area: {rectangle.GetArea()}");
                IShape square = new Square { Side = 10 };
                Console.WriteLine($"Square Area: {square.GetArea()}");
            }
        }
    }
}
