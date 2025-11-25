/*using System;

class Program
{
    static void Main()
    {
        Random random = new Random();

        int randomInt = random.Next(100);


        Console.WriteLine("Random Integer: " + randomInt);
    }
}


using System;

class Program
{
    static void Main()
    {
        Random random = new Random();

        double randomDouble = random.NextDouble();

        Console.WriteLine("Random double: " + randomDouble);
    }
}*/


using System;

class Program
{
    static void Main()
    {
        Random random = new Random();

        double min = 1.5;
        double max = 3.5;
        double randomDoubleRange = min + (random.NextDouble() * (max - min));
        Console.WriteLine(randomDoubleRange);
    }
}