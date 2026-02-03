using System;

class Program
{
    static void Main(string[] args)
    {
        double radius, area;

        Console.Write("Enter the radius of the circle: ");
        radius = Convert.ToDouble(Console.ReadLine());

        area = Math.PI * radius * radius;

        Console.WriteLine("The Area of the circle is: " + area);
        Console.ReadLine();
    }
}
