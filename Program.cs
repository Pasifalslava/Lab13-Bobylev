class Program
{
    static void Main()
    {
        ShowMessage();
        Greet("Вячеслав");

        int sum = Add(12, 8);
        Console.WriteLine(sum);
        Console.WriteLine(Add(20, 15));

        Console.WriteLine(IsEven(7) ? "7 — чётное" : "7 — нечётное");
        Console.WriteLine(IsEven(20) ? "20 — чётное" : "20 — нечётное");
        Console.WriteLine(IsEven(-4) ? "-4 — чётное" : "-4 — нечётное");

        Console.WriteLine(Max(100, 40));
        Console.WriteLine(Max(-5, -2));
        Console.WriteLine(Max(10, 10));
    }

    static void ShowMessage()
    {
        Console.WriteLine("Я учусь создавать методы в C#");
    }

    static void Greet(string name)
    {
        Console.WriteLine($"Добро пожаловать, {name}!");
    }

    static int Add(int a, int b)
    {
        return a + b;
    }

    static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    static int Max(int a, int b)
    {
        if (a > b)
        {
            return a;
        }
        else
        {
            return b;
        }
    }
}
