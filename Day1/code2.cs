using System;

static class Code2
{
    public static void Main()
    {
        Console.WriteLine("Enter your First number:");
        if (!int.TryParse(Console.ReadLine(), out int a))
        {
            Console.WriteLine("Please enter a valid integer.");
            return;
        }

        Console.WriteLine("Enter your 2nd number:");
        if (!int.TryParse(Console.ReadLine(), out int b))
        {
            Console.WriteLine("Please enter a valid integer.");
            return;
        }

        Console.WriteLine("CALCULATIONS:");
        Console.WriteLine($"ADDITION: {a + b}");
        Console.WriteLine($"SUBTRACTION: {a - b}");
        Console.WriteLine($"MULTIPLICATION: {a * b}");
        Console.WriteLine(b == 0
            ? "DIVISION: cannot divide by zero"
            : $"DIVISION: {(double)a / b}");
        Console.WriteLine(b == 0
            ? "MODULUS: cannot divide by zero"
            : $"MODULUS: {a % b}");
    }
}
