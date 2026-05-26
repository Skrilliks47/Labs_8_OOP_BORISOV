using ResultLab;

class Program
{
    static void Main()
    {
        // Успешный сценарий
        Console.WriteLine("=== Успешный сценарий ===");
        var resultSuccess = GetUser(1);
        
        if (resultSuccess.IsSuccess)
        {
            Console.WriteLine("Операция выполнена успешно.");
            Console.WriteLine(resultSuccess.Value);
        }
        else
        {
            Console.WriteLine("Произошла ошибка:");
            Console.WriteLine(resultSuccess.Error);
        }
        
        Console.WriteLine("\n=== Сценарий с ошибкой ===");
        var resultError = GetUser(-5);
        
        if (resultError.IsSuccess)
        {
            Console.WriteLine("Операция выполнена успешно.");
            Console.WriteLine(resultError.Value);
        }
        else
        {
            Console.WriteLine("Произошла ошибка:");
            Console.WriteLine(resultError.Error);
        }
    }
    
    static Result<User> GetUser(int id)
    {
        if (id <= 0)
        {
            return Result<User>.Failure("Идентификатор пользователя должен быть положительным.");
        }
        
        var user = new User { Id = id, Name = "Богдан" };
        return Result<User>.Success(user);
    }
}