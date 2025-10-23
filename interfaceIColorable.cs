using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    // Interface IColorable
    public interface IColorable
    {
        void HowToColor();
    }

    // Lớp cha Shape
    public abstract class Shape
    {
        public abstract double GetArea();
    }

    // Lớp Circle
    public class Circle4 : Shape
    {
        public double Radius { get; set; }
        public Circle4(double radius) { Radius = radius; }
        public override double GetArea() => Math.PI * Radius * Radius;
    }

    // Lớp Rectangle
    public class Rectangle1 : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public Rectangle1(double width, double height)
        {
            Width = width; Height = height;
        }
        public override double GetArea() => Width * Height;
    }

    // Lớp Square triển khai IColorable
    public class Square1 : Shape, IColorable
    {
        public double Side { get; set; }
        public Square1(double side) { Side = side; }
        public override double GetArea() => Side * Side;
        public void HowToColor() => Console.WriteLine("Color all four sides.");
    }
    internal class interfaceIColorable
    {
        public static void Test()
        {
            Shape[] shapes = {
                new Circle4(3),
                new Rectangle1(4, 5),
                new Square1(6)
            };

            foreach (Shape s in shapes)
            {
                Console.WriteLine($"Area = {s.GetArea()}");
                if (s is IColorable colorable)
                    colorable.HowToColor();
                Console.WriteLine();
            }
        }
    }
}
