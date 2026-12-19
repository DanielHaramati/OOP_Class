using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Animals
{
   public class Mammal : Animal
    {
        private double milk;

        public const int CAL_IN_MILK = 500;

        public Mammal(double milk) : base()
        {
            this.milk = milk;
        }

        public Mammal(string name,string gender,double energy,double milk)
            :base(name,gender,energy)
        {
            this.milk = milk;
        }

        public string GetMammalName()
        {
            return this.GetName(); 
        }

        public double GetMilk()
        {
            return this.milk;
        }

        public void AddMilk(double milk)
        {
            this.milk += milk;
        }

        public override string Description()
        {
            return base.Description() + "and Mammal is \n" + "milk:" + this.milk;
        }


        //public void nurseFrom(Mammal mom)
        //{
        //    if(mom.gender.Equals("Female"))
        //    {
        //        this.energy += mom.milk * CAL_IN_MILK;

        //        mom.energy -= mom.milk * CAL_IN_MILK;

        //        mom.milk = 0;
        //    }
        //}

        //public void nurseSomeOne(Mammal baby)
        //{
        //    if (this.gender.Equals("Female"))
        //    {
        //        baby.energy += this.milk * CAL_IN_MILK;

        //        this.energy -= this.milk * CAL_IN_MILK;

        //        this.milk = 0;
        //    }
        //}

        //public override string Description()
        //{
        //    return  "Mammal has-- Milk:" + this.milk + base.Description() + " \n";
        //}
    }
}
