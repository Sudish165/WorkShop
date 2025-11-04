// See https://aka.ms/new-console-template for more information

using System;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Create a single-dimensional integer array with 5 favorite numbers
        int[] favoriteNumbers = { 23, 7, 42, 15, 89 };

        Console.WriteLine("Original Array:");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.WriteLine(favoriteNumbers[i]);
        }

        // Step 2: Sort the array in ascending order
        Array.Sort(favoriteNumbers);
        Console.WriteLine("\nArray after sorting in ascending order:");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.WriteLine(favoriteNumbers[i]);
        }

        // Step 3: Reverse the array (to get descending order)
        Array.Reverse(favoriteNumbers);
        Console.WriteLine("\nArray after reversing (descending order):");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.WriteLine(favoriteNumbers[i]);
        }

        // Step 4: Find the position of a specific number using Array.IndexOf()
        int searchNumber = 42;
        int position = Array.IndexOf(favoriteNumbers, searchNumber);

        if (position != -1)
        {
            Console.WriteLine($"\nNumber {searchNumber} found at index position: {position}");
        }
        else
        {
            Console.WriteLine($"\nNumber {searchNumber} not found in the array.");
        }
    }
}

