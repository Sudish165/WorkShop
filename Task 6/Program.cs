// See https://aka.ms/new-console-template for more information

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Create a List<string> with 3 favorite fruits
        List<string> fruits = new List<string> { "Mango", "Apple", "Banana" };

        // Step 2: Add a new fruit to the list
        fruits.Add("Orange");

        // Step 3: Remove one fruit from the list
        fruits.Remove("Banana");

        // Step 4: Print all fruits using foreach loop
        Console.WriteLine("=== List of Fruits ===");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        // Step 5: Create a Dictionary<int, string> (Fruit ID -> Fruit Name)
        Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
        {
            { 1, "Mango" },
            { 2, "Apple" },
            { 3, "Orange" }
        };

        // Step 6: Add a new entry to the dictionary
        fruitDictionary.Add(4, "Grapes");

        // Step 7: Print all key-value pairs
        Console.WriteLine("\n=== Fruit Dictionary (ID -> Name) ===");
        foreach (KeyValuePair<int, string> entry in fruitDictionary)
        {
            Console.WriteLine($"ID: {entry.Key}, Name: {entry.Value}");
        }
    }
}

