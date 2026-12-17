class Program
{
    static void Main()
    {
        ShowMessage();
        Greet("Вячеслав");

        int sum = Add(12, 8);
        Console.WriteLine(sum);
        Console.WriteLine(IsEven(20) ? "20 — чётное" : "20 — нечётное");
        Console.WriteLine(Max(100, 40));

        Console.WriteLine(DoubleNumber(7));
        Console.WriteLine(Difference(15, 6));

        Console.Write("Введите целое число: ");
        int number = int.Parse(Console.ReadLine()!);

        bool result = Check(number);

        Console.WriteLine(result
            ? "Условие выполняется"
            : "Условие не выполняется");
    }

    static bool Check(int number)
    {
        return number % 2 == 0;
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

    static int DoubleNumber(int number)
    {
        return number * 2;
    }

    static int Difference(int a, int b)
    {
        return a - b;
    }
}
