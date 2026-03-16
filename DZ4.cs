static void Mita()
{
    Console.WriteLine("Enter time");
    int time = Int32.Parse(Console.ReadLine());
    bool key;
    int run;
    Console.WriteLine("Have a key?");
    string havekey = Console.ReadLine();
    switch (havekey)
    {
        case "yes":
            key = true;
            break;
        default:
            key = false;
            break;
    }
    if (key == true)
    {
        run = 3;
    }
    else
    {
        run = 7;
    }
    if (time < run)
    {
        Console.WriteLine("Too late to escape");
    }
    else
    {
        Console.WriteLine("Escape is possible");
    }
}
Mita();