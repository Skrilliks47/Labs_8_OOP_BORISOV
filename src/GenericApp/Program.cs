using GenericApp;

class Program
{
    static void Main()
    {
        Repository<User> userRepo = new Repository<User>();
        userRepo.Add(new User { Name = "Егор", Age = 20 });
        userRepo.Add(new User { Name = "Кирилл", Age = 21 });
        
        Console.WriteLine("Пользователи:");
        userRepo.PrintAll();
        
        Console.WriteLine();
        
        Repository<Product> productRepo = new Repository<Product>();
        productRepo.Add(new Product { Title = "Ноутбук", Price = 50000 });
        productRepo.Add(new Product { Title = "Телефон", Price = 40000 });
        
        Console.WriteLine("Товары:");
        productRepo.PrintAll();
    }
}