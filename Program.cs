int a = 0, b = 0, adv = 50, gameA = 0, gameB = 0, setA = 0, setB = 0, maxGame = 6, maxSet = 2;

Console.Clear();

while (true)
{
    Console.WriteLine("Kdo dostal bod? (a/b)");
    string input = Console.ReadLine();
    if (input == "a")
    {
        if (a == 0 || a == 15)
        {
            a = a + 15;
        }
        else if (a == 30)
        {
            a = a + 10;
        }
        else if (a == 40)
        {
            a = adv;
        }
        else if (a == adv)
        {
            a = 0;
            b = 0;
            gameA++;
        }
    }
    else if (input == "b")
    {
        if (b == 0 || b == 15)
        {
            b = b + 15;
        }
        else if (b == 30)
        {
            b = b + 10;
        }
        else if (b == 40)
        {
            b = adv;
        }
        else if (b == adv)
        {
            a = 0;
            b = 0;
            gameB++;
        }

        Console.WriteLine(b);
    }
    else
    {
        Console.WriteLine("Neplatny vstup!");
    }

    /*
    while (a == adv)
    {
        if (input == "b")
        {
            a = 40;
        }
    }

    while (b == adv)
    {
        if (input == "a")
        {
            b = 40;
        }
    }
    */
    
    if (gameA == maxGame)
    {
        gameA = 0;
        setA++;
    }

    if (gameB == maxGame)
    {
        gameB = 0;
        setB++;
    }

    if (a == adv)
    {
        Console.WriteLine($"SETY: {setA} - {setB}"); 
        Console.WriteLine($"GAMY: {gameA} - {gameB}");
        Console.WriteLine($"BODY: A - {b}");
    } else if (b == adv)
    {
        Console.WriteLine($"SETY: {setA} - {setB}"); 
        Console.WriteLine($"GAMY: {gameA} - {gameB}");
        Console.WriteLine($"BODY: {a} - A");
    } else
    {
        Console.WriteLine($"SETY: {setA} - {setB}"); 
        Console.WriteLine($"GAMY: {gameA} - {gameB}");
        Console.WriteLine($"BODY: {a} - {b}");
    }
    
    if (setA == maxSet)
    {
        Console.WriteLine("");
        Console.WriteLine("Hrac A vyhral!");
        break;
    }
    
    if (setB == maxSet)
    {
        Console.WriteLine("");
        Console.WriteLine("Hrac B vyhral!");
        break;
    }
}