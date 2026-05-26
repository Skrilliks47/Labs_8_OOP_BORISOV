using GenericApp;

class Program
{
    static void Main()
    {
        // Тестируем Swap
        int x = 10, y = 20;
        Console.WriteLine($"До обмена: x = {x}, y = {y}");
        Helper.Swap(ref x, ref y);
        Console.WriteLine($"После обмена: x = {x}, y = {y}");
        
        // Обмен строк
        string str1 = "Hello", str2 = "World";
        Console.WriteLine($"\nДо обмена: str1 = {str1}, str2 = {str2}");
        Helper.Swap(ref str1, ref str2);
        Console.WriteLine($"После обмена: str1 = {str1}, str2 = {str2}");
        
        Console.WriteLine();
        
        // Тестируем PrintArray
        int[] numbers = { 1, 2, 3, 4, 5 };
        Console.Write("Массив чисел: ");
        Helper.PrintArray(numbers);
        
        string[] words = { "C#", "Generics", "ООП" };
        Console.Write("Массив строк: ");
        Helper.PrintArray(words);
    }
}