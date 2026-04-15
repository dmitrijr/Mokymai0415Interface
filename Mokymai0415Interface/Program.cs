using System;

namespace Mokymai0415Interface
{
    public class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public abstract class Shape
    {
        public abstract double GetArea();
        public abstract double GetPerimeter();
    }

    public interface IShape
    {
        Point Location { get; set; }

        double GetArea();

        double GetPerimeter();
    }

    public class Rectangle : IShape
    {
        public Point Location { get; set; }

        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double GetArea()
        {
            return Width * Height;
        }

        public double GetPerimeter()
        {
            return 2 * (Width + Height);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var shapes = new List<IShape>();

            shapes.Add(new Rectangle(10, 12));
            shapes.Add(new Rectangle(5, 2));

            var r = new Rectangle(52, 23);
            r.Location = new Point();

            for (int i = 0; i < shapes.Count; i++)
            {
                shapes[i].Location = new Point();
                Console.WriteLine(shapes[i].GetArea());
            }
        }
    }
}