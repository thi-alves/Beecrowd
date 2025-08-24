using System;

class URI
{
    static void Main(string[] args)
    {
        double A = double.Parse(Console.ReadLine());
        double B = double.Parse(Console.ReadLine());
        double C = double.Parse(Console.ReadLine());
        double D = double.Parse(Console.ReadLine());

        double difference = A * B - C * D;

        Console.WriteLine($"DIFERENCA = {difference}");
    }
}