using System;
using System.Collections;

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

    public class Program
    {
        static void Main(string[] args)
        {
            var shapes = new List<IShape>();

            shapes.Add(new Rectangle(10, 12));
            shapes.Add(new Rectangle(5, 2));

            for (int i = 0; i < shapes.Count; i++)
            {
                Console.WriteLine(shapes[i].GetArea());
            }

            Console.WriteLine("foreach:");

            foreach (var item in shapes)
            {
                Console.WriteLine(item.GetArea());
            }

            Console.WriteLine("my list:");
            var myList = new MyList();
            for (int i = 0; i < MyList.MaxSize; i++)
            {
                myList.Add(i);
            }
            myList.Reset();

            foreach (var item in myList)
            {
                Console.WriteLine(item);
            }
        }

        public class MyList : IEnumerable, IEnumerator
        {
            public const int MaxSize = 1000;
            private int[] array = new int[MaxSize];
            private int index = -1;
            public object Current => array[index];

            public void Add(int value)
            {
                array[++index] = value;
            }

            public IEnumerator GetEnumerator()
            {
                return this;
            }

            public bool MoveNext()
            {
                index++;
                return index < MaxSize;
            }

            public void Reset()
            {
                index = -1;
            }
        }
    }
}