class Program
{
    static void Main()
    {
        ShowMessage();
        ShowMessage();

        Greet("Анна");
        Greet("Иван");
        Greet("Вячеслав");
    }

    static void ShowMessage()
    {
        Console.WriteLine("Я учусь создавать методы в C#");
    }

    static void Greet(string name)
    {
        Console.WriteLine($"Добро пожаловать, {name}!");
    }
}
