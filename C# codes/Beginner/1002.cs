using System;

class URI
{
    static void Main(string[] args)
    {
        double R = double.Parse(Console.ReadLine());

        //Solution 1: calculating the circle area inside Console.WriteLine (better for programming competitions, compact and faster to write).
        //Solução 1: calculando a área do círculo dentro do Console.WriteLine (melhor para competições de programação, compacta e rápido de escrever).
        Console.WriteLine($"A={(3.14159 * R * R):F4}");

        //Solution 2: creating variable to represent pi value, storing circle area value in a variable and then printing it (cleaner code)
        //Solução 2: criando uma variável para representar o valor de pi, armazenando a área do círculo em uma variável e imprimindo ela (código mais limpo)
        /*
        double pi = 3.14159;
        double circleArea = pi * R * R;
        Console.WriteLine($"A={circleArea:F4}");
        */  
    }
}