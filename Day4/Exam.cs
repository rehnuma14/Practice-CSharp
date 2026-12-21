using System;
using System.ComponentModel;


namespace Prog
{
    class Code
    {
        static void Main(string [] args)
        {
            int n=int.Parse(Console.ReadLine()),nl=0;
            int [] arr= new int[n];
            int [] na=new int[0];
            for(int i = 0; i < n; i++)
            {
                arr[i]=int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < n; i++)
            {
                if (arr[i] % 4 == 0 && arr[i] % 100 != 0)
                {
                    Console.WriteLine(arr[i] + " -> Leap Year");
                    na=na.Append(arr[i]).ToArray();

                }
                else if (arr[i] % 400 == 0)
                {
                    Console.WriteLine(arr[i] + " -> Leap Year");
                    na = na.Append(arr[i]).ToArray();
                }
                else
                {
                    Console.WriteLine(arr[i] + " -> Not Leap Year");
                    nl++;
                }
            }

            Console.WriteLine("Leap = "+(n-nl)+", Not Leap = "+nl);
            Console.WriteLine("Leap years: ");
            for(int i = 0; i < na.Length; i++)
            {
                Console.Write(na[i]+" ");
            }
            Console.WriteLine();

            for(int i = 0; i < n; i++)
            {
                int x=arr[i];
                bool isleap=false;
                arr[i]++;
                while (!isleap)
                {
                    if((arr[i] % 4 == 0 && arr[i] % 100 != 0) || (arr[i] % 400 == 0)){
                        Console.WriteLine("Next leap year after "+x+" = "+ arr[i]);
                    isleap=true;
                    }
                    else
                    {
                        arr[i]++;
                    }
                    
                }
            }

        }
        }
    }
