using System;

namespace Prog
{
    class Code
    {
        static void Main(string [] args)
        {
            int n=int.Parse(Console.ReadLine());
            int[] arr=new int[n];
            for(int i = 0; i < n; i++)
            {
                arr[i]=int.Parse(Console.ReadLine());
            }

            for(int i = 0; i < n - 1; i++)
            {
                bool isSwap = false;
                for(int j = 0; j < n - i - 1; j++)
                {
                    if(arr[j]>arr[j+1]){
                        int temp=arr[j];
                        arr[j]=arr[j+1];
                        arr[j+1]=temp;
                        isSwap=true;
                    }
                    
                }
                if (!isSwap)
                    {
                        break;
                    }
            }
            Console.WriteLine("Sorted array is:");
            for(int i = 0; i < n; i++)
            {
                Console.Write(arr[i]+" ");
            }
        }
    }
}