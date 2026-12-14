using System;
 
namespace prac
{
    class Program
    {
        static void Main(string[] args)
        {
            double x=double.Parse(Console.ReadLine());
            int a=(int)x;

            int b=int.Parse(Console.ReadLine());

            if(a>=18 && b>=18){
                Console.WriteLine("Both are Adults");
            }
            else{
                Console.WriteLine("They are not adults.");
            }
        }
       
    }
}