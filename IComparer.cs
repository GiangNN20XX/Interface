using System;
using System.Collections.Generic;

namespace Practice
{
    // Lớp Circle2
    public class Circle2
    {
        private double radius;
        private string color;
        private bool filled;

        public Circle2() { radius = 1.0; color = "red"; filled = true; }
        public Circle2(double radius) { this.radius = radius; color = "red"; filled = true; }
        public Circle2(double radius, string color, bool filled)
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

    // So sánh Circle2
    public class CircleComparer : IComparer<Circle2>
    {
        public int Compare(Circle2? c1, Circle2? c2)
        {
            if (c1 == null || c2 == null) return 0;
            return c1.GetRadius().CompareTo(c2.GetRadius());
        }
    }

    internal static class ComparerTest
    {
        public static void Test()
        {
            Circle2[] circles =
            {
                new Circle2(3.6),
                new Circle2(),
                new Circle2(3.5, "indigo", false)
            };

            Console.WriteLine("Before sort:");
            foreach (var c in circles)
                Console.WriteLine(c);

            Array.Sort(circles, new CircleComparer());

            Console.WriteLine("\nAfter sort:");
            foreach (var c in circles)
                Console.WriteLine(c);
        }
    }
}
