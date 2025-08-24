using System;

class URI
{
    static void Main(string[] args)
    {
        int employeeNumber = int.Parse(Console.ReadLine());
        int workedHoursAmount = int.Parse(Console.ReadLine());
        double priceByWorkedHour = double.Parse(Console.ReadLine());

        double salary = workedHoursAmount * priceByWorkedHour;
        Console.WriteLine($"NUMBER = {employeeNumber}\nSALARY = U$ {salary:F2}");
    }
}