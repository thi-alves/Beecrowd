using System;

class URI
{
    static void Main(string[] args)
    {
        double A = double.Parse(Console.ReadLine());
        double B = double.Parse(Console.ReadLine());

        double average = (A * 7.5 + B * 3.5) / 11;

        Console.WriteLine($"MEDIA = {average}");
    }
}