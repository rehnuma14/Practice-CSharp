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
            int i=0;
            while(i<=n){
                Console.WriteLine();
                n++;
            }
            int i=0;
            while(i<=n){
                Console.WriteLine();
                n+=2;
            }
        }
    }
}
