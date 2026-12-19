using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Animals
{
    internal class Bird:Animal
    {
        public Bird() 
        {
            
        }

        public void Sing()
        {
            Console.WriteLine("Sing");
        }

        public override string Description()
        {
            return "I am a Bird";
        }

        public override string ToString()
        {
            return "I love Birds";
        }
    }
}
