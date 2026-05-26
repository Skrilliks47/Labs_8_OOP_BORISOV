using GenericApp;

class Program
{
    static void Main()
    {
        int maxInt = Calculator.Max(15, 30);
        Console.WriteLine($"Max из 15 и 30: {maxInt}");
        
        string maxStr = Calculator.Max("Apple", "Banana");
        Console.WriteLine($"Max из Apple и Banana: {maxStr}");
        
        double minDouble = Calculator.Min(3.14, 2.71);
        Console.WriteLine($"Min из 3.14 и 2.71: {minDouble}");
    }
}