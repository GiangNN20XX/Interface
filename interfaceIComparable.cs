using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    // Lớp Circle cơ bản
    public class Circle
    {
        private double radius;
        private string color;
        private bool filled;

        public Circle() { radius = 1.0; color = "red"; filled = true; }
        public Circle(double radius) { this.radius = radius; color = "red"; filled = true; }
        public Circle(double radius, string color, bool filled)
        {
            this.radius = radius;
            this.color = color;
            this.filled = filled;
        }

        public double GetRadius() => radius;

        public override string ToString()
        {
            return $"Circle[radius={radius}, color={color}, filled={filled}]";
        }
    }

    // Lớp ComparableCircle kế thừa Circle và cài đặt IComparable
    public class ComparableCircle : Circle, IComparable<ComparableCircle>
    {
        public ComparableCircle() { }
        public ComparableCircle(double radius) : base(radius) { }
        public ComparableCircle(double radius, string color, bool filled) : base(radius, color, filled) { }

        public int CompareTo(ComparableCircle? other)
        {
            if (other == null) return 1;
            if (GetRadius() > other.GetRadius()) return 1;
            else if (GetRadius() < other.GetRadius()) return -1;
            else return 0;
        }
    }

    internal class interfaceIComparable
    {
        public static void Test()
        {
            ComparableCircle[] circles =
            {
                new ComparableCircle(3.6),
                new ComparableCircle(),
                new ComparableCircle(3.5, "indigo", false)
            };

            Console.WriteLine("Before sort:");
            foreach (var c in circles)
                Console.WriteLine(c);

            Array.Sort(circles);

            Console.WriteLine("\nAfter sort:");
            foreach (var c in circles)
                Console.WriteLine(c);
        }
    }
}
