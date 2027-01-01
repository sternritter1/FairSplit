const int MaxPeople = 10;
string[] people = new string[MaxPeople];
int peopleCount = 0;

const int MaxExpenses = 50;
string[] expenseNames = new string[MaxExpenses];
int[] expenseAmouts = new int[MaxExpenses];
int[] expensePayers = new int[MaxExpenses];
int expenseCount = 0;


while (true)
{
    ShowMenu();

    int choice = ReadInt("Your choice",0,7);

    if(choice == 0)
    {
        break;
    }

    Console.WriteLine();

    switch (choice)
    {
        case 1:
            AddPerson();
            break;
        case 2:
            ShowPeople();
            break;
        case 3:
            AddExpense();
            break;
        // case 4:
        //     ShowBalances();
        //     break;
        // case 5:
        //     WhoPaysWhom();
        //     break;
        // case 6:
        //     Statistics();
        //     break;
        // case 7:
        //     DeleteLastExpense();
        //     break;    
    }

    Console.WriteLine();

  
}
Console.WriteLine("Good bye");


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

string ReadText(string question)
{
    while (true)
    {
        Console.Write($"{question}: ");
        string text = (Console.ReadLine() ?? "").Trim();

        if(text != "")
        {
            return text;
        }

        Console.WriteLine("Please type at least one character.");
    }
}


void AddPerson()
{
    Console.WriteLine("---Add Person---");

    if(peopleCount == MaxPeople)
    {
        Console.WriteLine($"List of people is full.Maximum is {MaxPeople}.");
        return;
    }

    string name = ReadText("Name");

    for(int i = 0;i < peopleCount; i++)
    {
        if(string.Equals(name, people[i], StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"{name} is already in the group.");
            return;
        }
    }

    people[peopleCount] = name;
    peopleCount++;

    Console.WriteLine($"{name} added. People in the group: {peopleCount}");
}

void ShowPeople()
{
    Console.WriteLine("---Show people---");

    if(peopleCount == 0)
    {
        Console.WriteLine("Nobody is in the group.");
        return;
    }

   PringPeople();
}

void AddExpense()
{
     Console.WriteLine("---Add Expense---");

     if(peopleCount < 2)
    {
        Console.WriteLine("There must be minimum 2 people.");
        return;
    } else if (expenseCount == MaxExpenses)
    {
        Console.WriteLine($"Maximum expenses are {MaxExpenses}.");
        return;
    }

    string expenseName = ReadText("What for");
    expenseNames[expenseCount] = expenseName;
    int expenseAmount = ReadInt("How much(CZK)",1,10000000);
    expenseAmouts[expenseCount] = expenseAmount;
    
    PringPeople();

    int expensePayer = ReadInt("Who paid",1,peopleCount) - 1;
    expensePayers[expenseCount] = expensePayer;
    Console.WriteLine($"{expenseName},{expenseAmount} paid by {people[expensePayer]}");
    expenseCount++;
}

void PringPeople()
{
    for(int i = 0;i < peopleCount; i++)
    {
        Console.WriteLine($"{i + 1}. {people[i]}");
    }
}