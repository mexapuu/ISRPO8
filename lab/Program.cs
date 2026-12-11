
PrintHeader("Отчёт за месяц");
PrintHeader("Итоги года");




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