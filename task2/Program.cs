using System;

class Circle
{
    // Declare a constant variable PI
    public const double PI = 3.14;

    // Method to calculate area
    public static double CalculateArea(double radius)
    {
        return PI * radius * radius;
    }

    // Method to calculate perimeter (circumference)
    public static double CalculatePerimeter(double radius)
    {
        return 2 * PI * radius;
    }
}

class Program
{
    static void Main()
    {
        // Trying to modify a constant
        // Circle.PI = 3.14159; // ❌ This line will cause a compilation error

        Console.WriteLine("Value of PI: " + Circle.PI);

        double radius = 5;
        Console.WriteLine($"Area of Circle: {Circle.CalculateArea(radius)}");
        Console.WriteLine($"Perimeter of Circle: {Circle.CalculatePerimeter(radius)}");
    }
}
