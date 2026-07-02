void listNumbers()
{
    int[] numbers = new int[10];

    for (int i = 0; i < numbers.Length; i++)
    {
        int number;
        Console.WriteLine($"Ingresá el número en la posición: {i}");
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.WriteLine("Ingresá un número válido");
        }
        numbers[i] = number;
    }

    for (int i = 0; i < numbers.Length; i++)
    {
        Console.WriteLine($"El número de la posición {i}: {numbers[i]}");
    }
}

void listAges()
{
    int totalOlderAge = 0;
    for (int i = 0; i < 5; i++)
    {
        int age;
        Console.WriteLine($"Ingresá la edad de la posición {i}");
        while (!int.TryParse(Console.ReadLine(), out age))
        {
            Console.WriteLine("Ingresá una edad válida");
        }

        if (age > 18)
        {
            totalOlderAge++;
        }
    }

    Console.WriteLine($"Cantidad de adultos mayores: {totalOlderAge}");
}

void listNames()
{
    string[] names = new string[5];

    for (int i = 0; i < names.Length; i++)
    {
        Console.WriteLine($"Ingresá el nombre del primer alumno en la posición: {i}");
        string name;
        while (string.IsNullOrWhiteSpace(name = Console.ReadLine()))
        {
            Console.WriteLine("Tenes que ingresar un nombre válido");
        }

        names[i] = name;
    }

    for (int i = 0; i < names.Length; i++)
    {
        Console.WriteLine($"{names[i]}");
    }
}

void listNotes()
{
    int[] studients = new int[8];

    for (int i = 0; i < studients.Length; i++)
    {
        int[] notes = new int[4];
        for (int k = 0; k < 4; k++)
        {
            int note;
            Console.WriteLine($"Ingresá la nota en la posición: {k}");
            while (!int.TryParse(Console.ReadLine(), out note))
            {
                Console.WriteLine("Ingresá una nota válida");
            }
            notes[k] = note;
        }
        int totalNote = 0;
        for (int j = 0; j < notes.Length; j++)
        {
            totalNote += notes[j];
        }
        Console.WriteLine($"El promedio total del estudiante: {i}: {(double)totalNote / notes.Length}");
    }
}

void smallerBigger()
{
    int isSmaller = 0;
    int isBigger = 0;

    for (int i = 0; i < 10; i++)
    {
        Console.WriteLine($"Ingresá el número: {i}");
        int number;
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.WriteLine("Ingresá un número válido");
        }

        if (i == 0)
        {
            isBigger = number;
            isSmaller = number;
        }
        else
        {
            if (number < isSmaller)
            {
                isSmaller = number;
            }

            if (number > isBigger)
            {
                isBigger = number;
            }
        }
    }

    Console.WriteLine($"El número mas grande es: {isBigger}");
    Console.WriteLine($"El número más chico es: {isSmaller}");
}

void totalShop()
{
    int[] cart = new int[5];
    for (int i = 0; i < 5; i++)
    {
        Console.WriteLine($"Ingresar el precio del producto en la posición: {i}");
        int price;
        while (!int.TryParse(Console.ReadLine(), out price))
        {
            Console.WriteLine("Ingresá un valor válido");
        }
        cart[i] = price;
    }

    double totalPrice = 0;

    for (int i = 0; i < cart.Length; i++)
    {
        totalPrice += cart[i];
    }

    Console.WriteLine($"El monto total a pagar es de: ${(double)totalPrice}");
}

void isPair()
{
    int[] numbers = new int[10];

    for (int i = 0; i < numbers.Length; i++)
    {
        Console.WriteLine("Ingresá el número");
        int number;

        while(!int.TryParse(Console.ReadLine(), out number))
        {
            Console.WriteLine("Ingresá un número válido");
        }

        numbers[i] = number;
    }

    int pair = 0;
    int odd = 0;

    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] % 2 == 0)
        {
            pair++;
        }

        if (numbers[i] % 2 == 1)
        {
            odd++;
        }
    }

    Console.WriteLine($"La cantidad de números pares es: {pair}");
    Console.WriteLine($"La cantidad de números impares es: {odd}");
}

isPair();