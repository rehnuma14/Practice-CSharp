using System;

namespace Prog
{
    class Code
    {
        static void Main(string [] args)
        {
            int n=int.Parse(Console.ReadLine());
            while (n > 0)
            {
                Console.WriteLine(n);
                n--;
            }
        }
    }
}