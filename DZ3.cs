static void Mita()
{
    Console.Write("Введите уровень страха персонажа: ");
    int fearLevel = Int32.Parse(Console.ReadLine());

    if (fearLevel >= 80)
    {
        Console.WriteLine("Panic mode activated!");
    }
    else
    {
        Console.WriteLine("Character is stable");
    }
}
Mita();
