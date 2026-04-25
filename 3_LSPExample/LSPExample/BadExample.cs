using System;
using System.Collections.Generic;
using System.Text;

namespace LSPExample
{
    public class BadExample
    {
        public abstract class Shape
        {
            public abstract double Width { get; set; }
            public abstract double Height { get; set; }
            public abstract double GetArea();
        }

        public class Rectangle : Shape
        {
            public override double Width { get; set; }
            public override double Height { get; set; }
            public override double GetArea()
            {
                return Width * Height;
            }
        }
        public class Square : Shape
        {
            public override double Width
            {
                get => _width;
                set
                {
                    _width = value;
                    _height = value; // breaks expected behavior
                }
            }
            public override double Height
            {
                get => _height;
                set
                {
                    _height = value;
                    _width = value; // breaks expected behavior
                }
            }
            private double _width;
            private double _height;
            public override double GetArea()
            {
                return _width * _height;
            }
        }

        public static class BadDemo
        {
            public static void Run()
            {
                Shape shape = new Rectangle();
                shape.Width = 5;
                shape.Height = 10;
                Console.WriteLine($"Rectangle Area: {shape.GetArea()}");

                shape = new Square();
                shape.Width = 5;
                shape.Height = 10;
                // Expectation broken: Square cannot behave like Rectangle
                Console.WriteLine($"Square Area: {shape.GetArea()}");


            }

        }
    }
}
