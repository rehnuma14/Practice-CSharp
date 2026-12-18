using System;

namespace Prog
{
    class code
    {
        static void Main(string [] args)
        {
            int a=int.Parse(Console.ReadLine());
            int b= int.Parse(Console.ReadLine());

            Console.WriteLine("What do you want to do?");
            Console.WriteLine("SUM/SUBS/MUL/DIV");

            String S=Console.ReadLine();

            switch (S)
            {
                case "add": Console.WriteLine("Addition is:"+(a+b));
                break;
                case "sub": Console.WriteLine("Substraction is:"+(a-b));
                break;
                case "mul": Console.WriteLine("Multiplication is:"+ (a*b));
                break;
                case "div": Console.WriteLine("Division of :"+ (a/b));
                break;
            }
        }
    }
}