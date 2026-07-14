string? choice="";

PasswordManager passwordManager = new PasswordManager();

while(choice != "3")
{
    ShowMenu();

    Console.Write("Auswahl: ");
    choice = Console.ReadLine();


    switch (choice)
    {
        case  "1":
            Console.Write("Website: ");
            string? website = Console.ReadLine();

            Console.Write("Username: ");
            string? username = Console.ReadLine();

            Console.Write("Password: ");
            string? password = Console.ReadLine();

            passwordManager.AddPassword(website!, username!, password!);
            break;

        case "2":
            passwordManager.ShowPasswords();
            break;

        case "3":
            Console.WriteLine("Program closed.");
            break;

    
        default:
            Console.WriteLine("Invalid choice");
            break;
    }

}

static void ShowMenu()
{
    Console.WriteLine("=======================");
    Console.WriteLine("    PASSWORD MANAGER   ");
    Console.WriteLine("=======================");
    Console.WriteLine("1. Add password");
    Console.WriteLine("2. Show password");
    Console.WriteLine("3. Exit");
}