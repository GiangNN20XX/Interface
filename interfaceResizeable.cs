using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    // Interface Resizeable
    public interface IResizeable
    {
        void Resize(double percent);
    }

    // Lớp Circle
    public class Circle3 : IResizeable
    {
        public double Radius { get; set; }

        public Circle3(double radius)
        {
            Radius = radius;
        }

        public double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public void Resize(double percent)
        {
            Radius += Radius * percent / 100;
        }

        public override string ToString() => $"Circle (r={Radius:F2})";
    }

    // Lớp Rectangle
    public class Rectangle : IResizeable
    {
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

        public void Resize(double percent)
        {
            Width += Width * percent / 100;
            Height += Height * percent / 100;
        }

        public override string ToString() => $"Rectangle (w={Width:F2}, h={Height:F2})";
    }

    // Lớp Square
    public class Square : IResizeable
    {
        public double Side { get; set; }

        public Square(double side)
        {
            Side = side;
        }

        public double GetArea()
        {
            return Side * Side;
        }

        public void Resize(double percent)
        {
            Side += Side * percent / 100;
        }

        public override string ToString() => $"Square (a={Side:F2})";
    }
    internal class interfaceResizeable
    {
        public static void Test()
        {
            Random rand = new Random();
            IResizeable[] shapes =
            {
                new Circle3(5),
                new Rectangle(4, 6),
                new Square(3)
            };

            foreach (var shape in shapes)
            {
                double oldArea = shape switch
                {
                    Circle3 c => c.GetArea(),
                    Rectangle r => r.GetArea(),
                    Square s => s.GetArea(),
                    _ => 0
                };

                double percent = rand.Next(1, 101);
                shape.Resize(percent);

                double newArea = shape switch
                {
                    Circle3 c => c.GetArea(),
                    Rectangle r => r.GetArea(),
                    Square s => s.GetArea(),
                    _ => 0
                };

                Console.WriteLine($"{shape}: tang {percent}%");
                Console.WriteLine($"  Dien tich truoc: {oldArea:F2}");
                Console.WriteLine($"  Dien tich sau:   {newArea:F2}\n");
            }
        }
    }
}
