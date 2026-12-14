using System;

Console.WriteLine("Enter your profile details:");

Console.Write("Enter your name: ");
string name = Console.ReadLine() ?? "Unknown";

Console.Write("Enter your age: ");
if (!int.TryParse(Console.ReadLine(), out int age))
{
    Console.WriteLine("Please enter a valid age.");
    return;
}

Console.Write("Enter your department: ");
string department = Console.ReadLine() ?? "Unknown";

Console.WriteLine();
Console.WriteLine("==== MY PROFILE ====");
Console.WriteLine($"My name is {name}");
Console.WriteLine($"I'm {age} years old.");
Console.WriteLine($"I'm from the Department of {department}.");