try
{
    Console.WriteLine(" ------------->Choinka dwojek<-------------");
    Console.WriteLine(" ===========================================\n");
    Console.Write(" ile poziomow choinki chcesz uzyskac?: ");
    int.TryParse(Console.ReadLine(), out int poziomy);

    if (poziomy >= 3 && poziomy <= 5)
    {
        int poziomyPnia = 2;

        Console.WriteLine(new string(' ', poziomy) + "*");

        for (int i = 0; i < poziomy; i++)
        {
            Console.Write(new string(' ', poziomy - i - 1));
            Console.Write("/");

            for (int j = 0; j < 2 * i + 1; j++)
            {
                if ((i + j) % 4 == 0 && i > 0)
                    Console.Write("0");
                else
                    Console.Write("2");
            }

            Console.WriteLine("\\");
        }

        for (int i = 0; i < poziomyPnia; i++)
        {
            Console.WriteLine(new string(' ', poziomy - 1) + "| |");
        }
        Console.WriteLine(new string(' ', poziomy - 2) + "=====");
        Console.WriteLine($"\nNarysowano choinke o liczbie poziomow: {poziomy}");
    }
    else if (poziomy >= 6 && poziomy <= 9)
    {
        int poziomyPnia = 3;

        Console.WriteLine(new string(' ', poziomy) + "*");

        for (int i = 0; i < poziomy; i++)
        {
            Console.Write(new string(' ', poziomy - i - 1));
            Console.Write("/");

            for (int j = 0; j < 2 * i + 1; j++)
            {
                if ((i + j) % 4 == 0 && i > 0)
                    Console.Write("0");
                else
                    Console.Write("2");
            }

            Console.WriteLine("\\");
        }

        for (int i = 0; i < poziomyPnia; i++)
        {
            Console.WriteLine(new string(' ', poziomy - 1) + "| |");
        }
        Console.WriteLine(new string(' ', poziomy - 2) + "=====");
        Console.WriteLine($"\nNarysowano choinke o liczbie poziomow: {poziomy}");
    }
    else if (poziomy >= 10 && poziomy <= 15)
    {
        int poziomyPnia = 4;

        Console.WriteLine(new string(' ', poziomy) + "*");

        for (int i = 0; i < poziomy; i++)
        {
            Console.Write(new string(' ', poziomy - i - 1));
            Console.Write("/");

            for (int j = 0; j < 2 * i + 1; j++)
            {
                if ((i + j) % 4 == 0 && i > 0)
                    Console.Write("0");
                else
                    Console.Write("2");
            }

            Console.WriteLine("\\");
        }

        for (int i = 0; i < poziomyPnia; i++)
        {
            Console.WriteLine(new string(' ', poziomy - 1) + "| |");
        }
        Console.WriteLine(new string(' ', poziomy - 2) + "=====");
        Console.WriteLine($"\nNarysowano choinke o liczbie poziomow: {poziomy}");
    }
    else if (poziomy > 15)
    {
        Console.WriteLine("max 15");
    }
    else
    {
        Console.WriteLine("minimalny poziom choinki: 3");
    }
}
catch (NullReferenceException ex)
{
    Console.WriteLine(ex.Message);
}
