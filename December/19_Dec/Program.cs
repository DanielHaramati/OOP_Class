using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace Animals
{
    class Program
    {
        static void Main(string[] args)
        {
            Animal[] arr_animal = new Animal[4];

            arr_animal[0] = new Animal();
            arr_animal[1] = new Mammal("Bob", "Male", 200, 10);
            arr_animal[2] = new Dog("Bonna", "Female", 3000, 30, 2);
            arr_animal[3] = new Bird();


            ////Virtual and Override
            ///
            //Console.WriteLine(arr_animal[0].Description());
            //Console.WriteLine("-------------");// Animal Object
            //Console.WriteLine(arr_animal[1].Description());
            //Console.WriteLine("-------------");// Animal Object
            //Console.WriteLine(arr_animal[2].Description());


            // Keyword is.....
            // Is Keyword checks which kind of object is created..

            for (int i = 0; i < arr_animal.Length; i++)
            {
                if(arr_animal[i] is Animal)
                    Console.WriteLine("I am an Animal");

                if (arr_animal[i] is Mammal)
                    Console.WriteLine("I am a Mammal");

                if (arr_animal[i] is Dog)
                    Console.WriteLine("I am a Dog");

                if (arr_animal[i] is Bird)
                    Console.WriteLine("I am an Bird");

                Console.WriteLine("=====================");
            }

            //Upcasting is always safe - no need checking for cast mistakes
            //1 - Dog Upcasting to Animal
            
            Dog d1 = new Dog("Bonna", "Female", 3000, 30, 2);
            Animal a1 = d1;  // Upcasting to Animal

            d1.Bones();// d1 is A Dog reference then i have access
                       // to all methods in dog,mammal,animal and object methods
                       // Bones() is a mthod in Dog

            a1.GetGender(); //// a1 is A Animal reference then i have access
                            // to all methods in animal and object methods
                            // GetGender() is a method in Animal

            a1.Description(); // if Override is declared it is always fired
                              // in the original Object - Dog..  
                              //DownCasting....

            //2 - Dog Upcasting to Mammal

            Mammal m1 = d1;
            m1.Description();

            //3 - Bird Upcasting to Animal
            Bird b1 = new Bird();

            Animal a2 = b1;
            a2.Description();

            //3 - Bird Upcasting to Object
            Object o1 = b1;
            Console.WriteLine(o1.ToString());

            //Is possible to Upcast when creating an object

            Animal a3 = new Mammal("Bob", "Male", 200, 10);

            //When upcasting is redudant to make explicit cast with ()

            Animal a4 = (Animal)d1;

            //Chained Upcasing...
            Mammal m2 = new Dog("Bonna", "Female", 3000, 30, 2); 
            Animal a5 = m2;

            // 2 kinds of errors-Compile error and RunTime Error

            //Compile Error
            //Dog d2 = new Mammal("Bob", "Male", 200, 10);
            //Mammal is not Dog-dog inheritance from Mammal

            //Compile Error
            //אין קשר בין סוגי הנתונים או מחלקות
            //Bird b2 = d1;

            //Compile Error
            //אין קשר בין סוגי הנתונים או מחלקות
            //Mammal mm = b1;

            //--------------------------------
            //Downcasting
            //Downcasting IS NOT always safe;

            Object o2 = new Animal();

            //Animal a6 = o2; // Compile error - 
                            //יש צורך בהמרה מפורשת - המרה כלפי מטה

            Animal a6 =(Animal)o2; // For downCasting is needed
                                   // explicit downCasting 

            Object o3 = new Mammal("Bob", "Male", 200, 10);
            Mammal m3=(Mammal)o3;
            m3.Description();

            Animal a7= new Animal();
            //Dog d4 = (Dog)a7; // RunTime Error
                              // הוא לא כלב אין אפשרות להמרה כלפי
                              // מטה כי האובייקט שנוצר 

            Animal a8 = new Animal();
            Dog d5 = null;

            if(a8 is Dog)
            {
                d5=(Dog)a8;
                Console.WriteLine("You are a dog!!!");
                d5.Bones();
            }
            else
                Console.WriteLine("I cant downcast to Dog");

            if(a8 is Dog)
                ((Dog)a8).Bones(); //RunTime Errror
            else
                Console.WriteLine("eRRROR");




        }


    }
}
