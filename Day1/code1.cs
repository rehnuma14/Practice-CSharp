//My Profile
using System;
class program{
    static void Main(){
Console.WriteLine("Enter your profile details:");

Console.WriteLine("Enter your name:");
String name=Console.ReadLine();

Console.WriteLine("Enter your Age:");
int Age=int.Parse(Console.ReadLine());

Console.WriteLine("Enter Your Department:");
String dept=Console.ReadLine();

Console.WriteLine("====MY PROFILE====");
Console.WriteLine("My Name is "+name);
Console.WriteLine("I'm "+Age+" years old.");
Console.WriteLine("I'm from Dept. of "+dept+".");
    }
}