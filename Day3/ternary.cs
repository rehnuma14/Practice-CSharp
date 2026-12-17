
using System;

namespace prac{
    class code{
        static void Main(string [] args)
        {
            int Age= int.Parse(Console.ReadLine());
            bool isAdult= (Age >= 18);
                Console.WriteLine(isAdult? "He is an adult":"He is not an adult");
            
        }
    }
}