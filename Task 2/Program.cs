// See https://aka.ms/new-console-template for more information

//Task 2
using System.Reflection.Metadata;

class Circle
{
    public const double PI = 3.14;

        public static double Area(double radius)
    {
        return PI * radius * radius;
    }

    public static double Perimeter(double radius)

    {
        return 2 * PI * radius;
    }

    class Program
    {
        static void Main(string[] args)
        {
            double radius = 6;
            double area = Circle.Area(radius);
            double perimeter = Circle.Perimeter(radius);

            Console.WriteLine($"For a circle with radius {radius}:");
            Console.WriteLine($"Area = {area}");
            Console.WriteLine($"Perimeter = {perimeter}");
        }
    }
    
        
}