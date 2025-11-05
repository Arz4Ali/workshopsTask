using System;

class Program
{
    static void Main()
    {
        // Step 1: Create a single-dimensional integer array with 5 favorite numbers
        int[] favoriteNumbers = { 7, 3, 9, 1, 5 };

        Console.WriteLine("Original Array:");
        foreach (int num in favoriteNumbers)
        {
            Console.Write(num + " ");
        }

        // Step 2: Sort the array in ascending order
        Array.Sort(favoriteNumbers);
        Console.WriteLine("\n\nSorted Array (Ascending):");
        foreach (int num in favoriteNumbers)
        {
            Console.Write(num + " ");
        }

        // Step 3: Reverse the sorted array
        Array.Reverse(favoriteNumbers);
        Console.WriteLine("\n\nReversed Array (Descending):");
        foreach (int num in favoriteNumbers)
        {
            Console.Write(num + " ");
        }

        // Step 4: Print each element using a for loop
        Console.WriteLine("\n\nArray Elements using for loop:");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.WriteLine($"Element at index {i}: {favoriteNumbers[i]}");
        }

        // Step 5: Find the position of a specific number using Array.IndexOf()
        int searchNumber = 9;
        int index = Array.IndexOf(favoriteNumbers, searchNumber);

        Console.WriteLine($"\nPosition of number {searchNumber}: {index}");
    }
}
