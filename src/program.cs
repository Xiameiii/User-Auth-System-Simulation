using UserAuthSystem.Services;

var authService = new AuthService();

while (true) {
    Console.WriteLine("\n--- USER AUTH SYSTEM ---");
    Console.WriteLine("1. Register | 2. Login | 3. Exit");
    Console.Write("Choice: ");
    string choice = Console.ReadLine()!;

    if (choice == "1") {
        Console.Write("User: "); string u = Console.ReadLine()!;
        Console.Write("Pass: "); string p = Console.ReadLine()!;
        if (authService.Register(u, p)) Console.WriteLine("Done!");
        else Console.WriteLine("Fail!");
    } 
    else if (choice == "2") {
        Console.Write("User: "); string u = Console.ReadLine()!;
        Console.Write("Pass: "); string p = Console.ReadLine()!;
        if (authService.Login(u, p)) Console.WriteLine("Welcome!");
        else Console.WriteLine("Wrong!");
    }
    else if (choice == "3") break;
}