using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    // Interface Edible
    public interface Edible
    {
        string HowToEat();
    }

    // Abstract class Animal
    public abstract class Animal
    {
        public abstract string MakeSound();
    }

    // Class Tiger
    public class Tiger : Animal
    {
        public override string MakeSound()
        {
            return "Tiger: roarrrrr!";
        }
    }

    // Class Chicken (implements Edible)
    public class Chicken : Animal, Edible
    {
        public override string MakeSound()
        {
            return "Chicken: cluck-cluck!";
        }

        public string HowToEat()
        {
            return "could be fried";
        }
    }

    // Abstract class Fruit
    public abstract class Fruit : Edible
    {
        public abstract string HowToEat();
    }

    // Class Apple
    public class Apple : Fruit
    {
        public override string HowToEat()
        {
            return "Apple could be slided";
        }
    }

    // Class Orange
    public class Orange : Fruit
    {
        public override string HowToEat()
        {
            return "Orange could be juiced";
        }
    }

    internal class interfaceEdible
    {
        // Hàm Test() để chạy kiểm thử
        public static void Test()
        {
            // Kiểm thử Animal
            Animal[] animals = { new Tiger(), new Chicken() };

            foreach (Animal animal in animals)
            {
                Console.WriteLine(animal.MakeSound());

                if (animal is Edible edibler)
                    Console.WriteLine(edibler.HowToEat());
            }

            // Kiểm thử Fruit
            Fruit[] fruits = { new Orange(), new Apple() };

            foreach (Fruit fruit in fruits)
            {
                Console.WriteLine(fruit.HowToEat());
            }
        }
    }
}
