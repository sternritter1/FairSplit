ShowMenu();

int choice = ReadInt("Your choice",0,7);


void ShowMenu()
{
    Console.WriteLine("== FairSplit ==");
    Console.WriteLine("1 - Add person");
    Console.WriteLine("2 - Show people");
    Console.WriteLine("3 - Add expense");
    Console.WriteLine("4 - Show balances");
    Console.WriteLine("5 - Who pays whom");
    Console.WriteLine("6 - Statistics");
    Console.WriteLine("7 - Delete last expense");
    Console.WriteLine("0 - Exit");
}

int ReadInt(string question, int min, int max)
{
    while (true)
    {
        Console.Write($"{question}: ");

        if(int.TryParse(Console.ReadLine(),out int number) && number >= min && number <= max)
        {
            return number;
        }

        Console.WriteLine($"Enter a whole number from {min} to {max}.");
    }
}


