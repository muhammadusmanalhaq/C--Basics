using System;

namespace ConsoleApp
{
    public abstract class Shape
    {
        public abstract double GetArea();
    }

    public class Circle : Shape
    {
        public double Radius { get; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    public class Rectangle : Shape
    {
        public double Width { get; }
        public double Height { get; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }
    }

    public class Abstraction
    {
        public static void Default()
        {
            Shape[] shapes = {
                new Circle(2),
                new Rectangle(4.0, 5.0)
            };

            foreach (var s in shapes)
            {
                Console.WriteLine($"Area: {s.GetArea():F2}");
            }
        }
    }
}