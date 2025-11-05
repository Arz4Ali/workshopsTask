using System;
using System.Collections.Generic;

class CollectionExample
{
    public void DisplayCollections()
    {
        // Step 1: Create a List<string> containing 3 favorite fruits
        List<string> fruits = new List<string> { "Mango", "Apple", "Banana" };

        // Step 2: Add a new fruit to the list
        fruits.Add("Orange");

        // Step 3: Remove one fruit from the list
        fruits.Remove("Apple");

        // Step 4: Print all fruits using foreach loop
        Console.WriteLine("List of Fruits:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        // Step 5: Create a Dictionary<int, string> with fruit IDs and names
        Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
        {
            { 1, "Mango" },
            { 2, "Banana" },
            { 3, "Orange" }
        };

        // Step 6: Add a new entry to the dictionary
        fruitDictionary.Add(4, "Strawberry");

        // Step 7: Print all key-value pairs
        Console.WriteLine("\nFruit Dictionary (ID -> Name):");
        foreach (KeyValuePair<int, string> item in fruitDictionary)
        {
            Console.WriteLine($"ID: {item.Key}, Fruit: {item.Value}");
        }
    }
}
