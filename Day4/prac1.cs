
using System;

namespace Prog
{
    class Code
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine()),s=0;
            int[] arr = new int[n];

            for (int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());
                s+=arr[i];
            }

            int a = 0, b = 0, c = 0, d = 0, f = 0,h=arr[0],hn=0;

            for (int i = 0; i < n; i++)
            {
                if (arr[i] > h)
                {
                    h=arr[i];
                    hn=i;
                }
                if (arr[i] >= 80 && arr[i] <= 100)
                {
                    Console.WriteLine("Student " + (i + 1) + ": " + arr[i] + " -> A");
                    a++;
                }
                else if (arr[i] >= 70 && arr[i] <= 79)
                {
                    Console.WriteLine("Student " + (i + 1) + ": " + arr[i] + " -> B");
                    b++;
                }
                else if (arr[i] >= 60 && arr[i] <= 69)
                {
                    Console.WriteLine("Student " + (i + 1) + ": " + arr[i] + " -> C");
                    c++;
                }
                else if (arr[i] >= 50 && arr[i] <= 59)
                {
                    Console.WriteLine("Student " + (i + 1) + ": " + arr[i] + " -> D");
                    d++;
                }
                else
                {
                    Console.WriteLine("Student " + (i + 1) + ": " + arr[i] + " -> F");
                    f++;
                }
            }

         Console.WriteLine("A="+a+", B="+b+" ,C="+c+" ,D="+d+" ,F="+f);
         Console.WriteLine("Highest = "+h+" (Student "+ hn+1+")");
         Console.WriteLine("Average = "+((float)s/n));
         Console.WriteLine("Passed = "+(n-f)+", Failed = "+f);
        }
    }
}
