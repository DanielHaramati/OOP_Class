using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Animals
{
   public class Animal
    {
        private string name;
        protected string gender;
        protected double energy;

        public Animal()
        {
            this.name = "jojo";
            this.gender = "male";
            this.energy = 100;
        }

        public Animal(string name, string gender, double energy)
        {
            this.name = name;
            this.gender = gender;
            this.energy = energy;
        }

        public void SetName(string name)
        {
            this.name = name;
        }

        public string GetGender()
        {
            return this.gender;
        }

        protected string GetName()
        {
            return this.name;
        }

       public virtual string Description()
        {
            string st = "Animal : ";
            st += "name:" + this.name + "\n" +
                "gender:" + this.gender + "\n" +
                "energy:" + this.energy;

            return st;
        }
    }
}
