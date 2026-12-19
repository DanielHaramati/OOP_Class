using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Animals
{
    public class Dog:Mammal
    {
        private int bark_level;

        public Dog(string name, string gender, double energy, 
            double milk, int bark_level):base(name,gender,energy,milk)
        {
            this.bark_level = bark_level;
        }

        //public override string Description()
        //{
        //    return "Dog is " + base.Description() + " has bark level:" + this.bark_level;
        //}

        public void Bones()
        {
            Console.WriteLine("bones");
        }

        public override string Description()
        {
            return base.Description() + "\n barks";
        }


    }
}
