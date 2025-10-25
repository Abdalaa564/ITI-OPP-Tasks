using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Day5
{
    public class Animal
    {
        public int Age { get; set; }
        public string Name { get; set; }
        public Animal() { }
        public Animal( int age, string name)
        {
            Age = age;
            Name = name;
        }
        public virtual void MakeNoise()
        {
            Console.WriteLine($"{Name} voice");
        }
    }
    public class Dog : Animal {
        public string Type { get; set; }
        public override void MakeNoise()
        {
            Console.WriteLine($"{Name} Type: {Type}");
        }
    }
    public class cat : Animal {
        public string Typee { get; set; }
        public override void MakeNoise()
        {
            Console.WriteLine($"{Name} Color : {Typee}");
        }
    }
    public class Persian : cat
    {
        public string Color { get; set; }
        public Persian() { }
        public Persian(string name, int age, string color)
        {
            Name = name;
            Age = age;
            Color = color;
        }

        public override bool Equals(object? obj)
        {

            if (obj == null )
                return false;
            else if (obj.GetType() != GetType())
            {
            cat cat1 = obj as cat;
            return Name == cat1.Name && Age == cat1.Age;
            }
            return false;

        }

    }
}
