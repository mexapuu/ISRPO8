
// PrintHeader("Отчёт за месяц");
// PrintHeader("Итоги года");


// Console.WriteLine(Max(10, 25));
// Console.WriteLine(Max(-5, -12));
// Console.WriteLine(Max(7, 7));


// Console.WriteLine(IsEven(4));
// Console.WriteLine(IsEven(7));
// Console.WriteLine(IsEven(0));


// int[] numbers = { 120, 45, 300, 80, 15, 210 };
// Console.WriteLine(Average(numbers));
// Console.WriteLine(CountGreater(numbers, 100));




// double c1 = 0;
// Console.WriteLine($"{c1} °C = {ToFahrenheit(c1)} °F");
// double c2 = 100;
// Console.WriteLine($"{c2} °C = {ToFahrenheit(c2)} °F");
// double c3 = 37;
// Console.WriteLine($"{c3} °C = {ToFahrenheit(c3)} °F");



// Console.WriteLine(Factorial(5));
// for (int i = 2; i <= 50; i++)
// {
//     if (IsPrime(i))
//     {
//         Console.Write(i + " ");
//     }
// }
// Console.WriteLine();


// int first = ReadPositive("Введите первое положительное число: ");
// int second = ReadPositive("Введите второе положительное число: ");
// Console.WriteLine($"Сумма: {Sum(first, second)}");





RunCalculatorMenu();


Console.WriteLine(Gcd(48, 18));
Console.WriteLine(Lcm(4, 6));




static void RunCalculatorMenu()
{
    int choice;
    do
    {
        Console.WriteLine("\n1 — сумма двух чисел");
        Console.WriteLine("2 — большее из двух чисел");
        Console.WriteLine("3 — факториал");
        Console.WriteLine("0 — выход");
        Console.Write("Выберите пункт: ");
        choice = int.Parse(Console.ReadLine()!);

        switch (choice)
        {
            case 1:
                int a1 = ReadPositive("Введите первое число: ");
                int b1 = ReadPositive("Введите второе число: ");
                Console.WriteLine($"Сумма: {Sum(a1, b1)}");
                break;
            case 2:
                int a2 = ReadPositive("Введите первое число: ");
                int b2 = ReadPositive("Введите второе число: ");
                Console.WriteLine($"Большее: {Max(a2, b2)}");
                break;
            case 3:
                int n = ReadPositive("Введите число: ");
                Console.WriteLine($"Факториал: {Factorial(n)}");
                break;
            case 0:
                Console.WriteLine("Выход из программы.");
                break;
            default:
                Console.WriteLine("Нет такого пункта");
                break;
        }
    }
    while (choice != 0);
}


static int Gcd(int a, int b)
{
    while (b != 0)
    {
        int temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

static int Lcm(int a, int b)
{
    return a / Gcd(a, b) * b;
}



static long Factorial(int n)
{
    long result = 1;
    for (int i = 2; i <= n; i++)
    {
        result *= i;
    }
    return result;
}


static int ReadPositive(string message)
{
    int number;
    do
    {
        Console.Write(message);
        number = int.Parse(Console.ReadLine()!);
    }
    while (number <= 0);

    return number;
}



static bool IsPrime(int n)
{
    if (n < 2)
    {
        return false;
    }
    for (int i = 2; i * i <= n; i++)
    {
        if (n % i == 0)
        {
            return false;
        }
    }
    return true;
}


static double ToFahrenheit(double celsius)
{
    return celsius * 9 / 5 + 32;
}



static void PrintLine()
{
    Console.WriteLine("^_^");
}

static void PrintHeader(string title)
{
    PrintLine();
    Console.WriteLine(title);
    PrintLine();
}



static int Sum(int a, int b)
{
    return a + b;
}

static int Max(int a, int b)
{
    if (a > b)
    {
        return a;
    }
    return b;
}

static bool IsEven(int n)
{
    return n % 2 == 0;
}


static int SumArray(int[] arr)
{
    int sum = 0;
    foreach (int x in arr)
    {
        sum += x;
    }
    return sum;
}

static double Average(int[] arr)
{
    return (double)SumArray(arr) / arr.Length;
}

static int CountGreater(int[] arr, int limit)
{
    int count = 0;
    foreach (int x in arr)
    {
        if (x > limit)
        {
            count++;
        }
    }
    return count;
}