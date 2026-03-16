static void Mita()
{
    Console.Write("Введите уровень доверия Миты: ");
    int trustLevel = Int32.Parse(Console.ReadLine());

    if (trustLevel >= 70)
    {
        Console.WriteLine("Mita trusts you");
    }
    else
    {
        Console.WriteLine("Mita does not trust you yet");
    }
}
Mita();