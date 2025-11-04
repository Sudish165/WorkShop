// See https://aka.ms/new-console-template for more information

using System;

class Program
{
    static void Main(string[] args)
    {
        // Declare and initialize variables of various types
        byte byteVar = 25;
        short shortVar = 3000;
        int intVar = 42;
        long longVar = 1234567890L;
        float floatVar = 5.67F;
        double doubleVar = 9.81;
        decimal decimalVar = 123.456M;
        char charVar = 'A';
        bool boolVar = true;

        // Convert integer value 42 to a string
        string intToString = intVar.ToString();

        // Convert string "3.14" to a double
        string strValue = "3.14";
        double stringToDouble = Convert.ToDouble(strValue);

        // Print all variables with labels
        Console.WriteLine("=== Variable Types and Values ===");
        Console.WriteLine($"byte: {byteVar}");
        Console.WriteLine($"short: {shortVar}");
        Console.WriteLine($"int: {intVar}");
        Console.WriteLine($"long: {longVar}");
        Console.WriteLine($"float: {floatVar}");
        Console.WriteLine($"double: {doubleVar}");
        Console.WriteLine($"decimal: {decimalVar}");
        Console.WriteLine($"char: {charVar}");
        Console.WriteLine($"bool: {boolVar}");

        Console.WriteLine("\n=== Type Conversions ===");
        Console.WriteLine($"Integer 42 converted to string: \"{intToString}\"");
        Console.WriteLine($"String \"3.14\" converted to double: {stringToDouble}");
    }
}

