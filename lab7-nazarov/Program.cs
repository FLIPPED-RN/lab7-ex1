try
{
    Console.Write("Введите a: ");
    double a = ReadDouble();

    Console.Write("Введите b: ");
    double b = ReadNonZeroDouble();

    Console.Write("Введите c: ");
    double c = ReadDouble();

    Console.Write("Введите d: ");
    double d = ReadDouble();

    Console.Write("Введите e: ");
    double e = ReadNonZeroDouble();

    Console.Write("Введите f: ");
    double f = ReadDouble();

    double firstError = Math.Abs(a / b - c);
    double secondError = Math.Abs(d / e - f);

    if (firstError < secondError)
        Console.WriteLine("первое равенство точнее");
    else if (secondError < firstError)
        Console.WriteLine("второе равенство точнее");
    else
        Console.WriteLine("равенства одинаково точны");
}
catch (Exception ex)
{
    Console.WriteLine("обнаружена ошибка: " + ex.Message);
}

double ReadDouble()
{
    while (true)
    {
        if (double.TryParse(Console.ReadLine(), out double value))
            return value;

        Console.WriteLine("ошибка ввода, повторите ввод");
    }
}
double ReadNonZeroDouble()
{
    while (true)
    {
        double value = ReadDouble();
        if (value != 0)
            return value;

        Console.WriteLine("деление на ноль запрещено");
    }
}