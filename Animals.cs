using System;
using System.Collections.Generic;
using System.Text;

namespace AnimalKingdom
{
    public abstract class Animals
    {
        public void Eat()
        {
            Console.WriteLine("Nom Nom Nom");
        }
        public void Sleep()
        {
            Console.WriteLine("zzzzzzzz");
        }
    }
    public class Dog : Animals
    {
        public void Bark()
        {
            Console.WriteLine("Woof Woof");
        }
    }
    public class Cat : Animals
    {
        public void Meow()
        {
            Console.WriteLine("Meeeeoooowwww");
        }
    }
    public class Bird : Animals
    {
        public void Fly()
        {
            Console.WriteLine("Flap Flap Flap");
        }
    }
}
