using System;

class Program
{
    static void Main()
    {
        // Declare and initialize variables of various data types
        byte byteVar = 10;
        short shortVar = 200;
        int intVar = 1000;
        long longVar = 50000L;
        float floatVar = 3.14f;
        double doubleVar = 9.81;
        decimal decimalVar = 19.99m;
        char charVar = 'A';
        bool boolVar = true;

        // Type conversions
        string intToString = intVar.ToString();      // Convert int to string
        double stringToDouble = Convert.ToDouble("3.14");  // Convert string to double

        // Print all variables with labels
        Console.WriteLine("=== Data Types and Values ===");
        Console.WriteLine($"byte: {byteVar}");
        Console.WriteLine($"short: {shortVar}");
        Console.WriteLine($"int: {intVar}");
        Console.WriteLine($"long: {longVar}");
        Console.WriteLine($"float: {floatVar}");
        Console.WriteLine($"double: {doubleVar}");
        Console.WriteLine($"decimal: {decimalVar}");
        Console.WriteLine($"char: {charVar}");
        Console.WriteLine($"bool: {boolVar}");

        Console.WriteLine("\n=== Type Conversion Results ===");
        Console.WriteLine($"Integer to String: {intToString}");
        Console.WriteLine($"String to Double: {stringToDouble}");
    }
}
