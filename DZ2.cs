static void Mita()
{
    Console.Write("Введите количество энергии у героя: ");
    int heroEnergy = Int32.Parse(Console.ReadLine());

    Console.Write("Введите количество энергии у Миты: ");
    int mitaEnergy = Int32.Parse(Console.ReadLine());

    if (heroEnergy > mitaEnergy)
    {
        Console.WriteLine("Hero has more energy");
    }
    else if (mitaEnergy > heroEnergy)
    {
        Console.WriteLine("Mita has more energy");
    }
    else
    {
        Console.WriteLine("Equal energy");
    }
}
Mita();