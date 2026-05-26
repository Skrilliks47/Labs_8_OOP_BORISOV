// Решение - обобщённый класс Storage<T>

class Storage<T>
{
    private T value;
    public void SetValue(T val) { value = val; }
    public T GetValue() { return value; }
}

class Program
{
    static void Main()
    {
        Storage<int> intStorage = new Storage<int>();
        intStorage.SetValue(42);
        Console.WriteLine($"Int: {intStorage.GetValue()}");
        
        Storage<string> strStorage = new Storage<string>();
        strStorage.SetValue("Hello");
        Console.WriteLine($"String: {strStorage.GetValue()}");
    }
}