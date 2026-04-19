using System.Linq.Expressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

static void task(string mass, int num)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\nЗадание №{num}. {mass} ");
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine();
}

//task("Цветочная клумба имеет форму круга. По заданному радиусу вычислить ее\r\nпериметр и площадь", 1);

//Console.Write("Введите радиус окружности: ");

//double radius;

//while (true)
//{
//    try
//    {
//        radius = Convert.ToInt16(Console.ReadLine());
//        break;
//    }
//    catch (Exception e)
//    {
//        Console.ForegroundColor = ConsoleColor.Red;
//        Console.WriteLine($"Ошибка: {e.Message}\nПопробуйте снова\n");
//        Console.ForegroundColor = ConsoleColor.White;
//        Console.WriteLine("Нажмите чтобы продолжить . . .");
//        Console.ReadKey();
//    }
//}

//Console.WriteLine($"Периметр - {2 * Math.PI * radius:F2}");
//Console.WriteLine($"Площадь - {Math.PI * radius * radius:F2}");

//task("Вычислить периметр и площадь прямоугольного треугольника по заданному\r\nкатету и острому углу", 2);

//Console.Write("Ввесиде катет треугольника: ");

//double cath;        // Катет 

//while (true)
//{
//    try
//    {
//        cath = Convert.ToInt16(Console.ReadLine());
//        break;
//    }
//    catch (Exception e)
//    {
//        Console.ForegroundColor = ConsoleColor.Red;
//        Console.WriteLine($"Ошибка: {e.Message}\nПопробуйте снова\n");
//        Console.ForegroundColor = ConsoleColor.White;
//        Console.WriteLine("Нажмите чтобы продолжить . . .");
//        Console.ReadKey();
//    }
//}

//Console.Write("Ввесиде острый угол треугольника: ");

//double corn;        // Угол

//while (true)
//{
//    try
//    {
//        corn = Convert.ToInt16(Console.ReadLine());
//        break;
//    }
//    catch (Exception e)
//    {
//        Console.ForegroundColor = ConsoleColor.Red;
//        Console.WriteLine($"Ошибка: {e.Message}\nПопробуйте снова\n");
//        Console.ForegroundColor = ConsoleColor.White;
//        Console.WriteLine("Нажмите чтобы продолжить . . .");
//        Console.ReadKey();
//    }
//}

//Console.WriteLine("Был введен:\nпротиволежащий угол - 1\nприлежащий угол - 2");

//int number = 0;

//while (true)
//{
//    try
//    {
//        number = Convert.ToInt16(Console.ReadLine());
//    }
//    catch (Exception e)
//    {
//        Console.ForegroundColor = ConsoleColor.Red;
//        Console.WriteLine($"Ошибка: {e.Message}\nПопробуйте снова\n");
//        Console.ForegroundColor = ConsoleColor.White;
//        Console.WriteLine("Нажмите чтобы продолжить . . .");
//        Console.ReadKey();
//    }
//    if (number == 1 || number == 2) 
//    {
//        break;
//    }
//    else
//    {
//        Console.WriteLine("1 или 2");
//    }
//}

//double rad = corn * Math.PI / 180;

//switch (number)
//{
//    case 1: 
//        Console.WriteLine($"Площадь - { (cath * cath) / (2 * Math.Tan(rad)) :F4}");
//        break;
//    case 2:
//        Console.WriteLine($"Площадь - { (cath * cath * Math.Tan(rad)) / 2 :F4}");
//        break;
//}

//task("По заданному диаметру вычислить длину и площадь окружности.", 3);

//Console.Write("Введите диаметр окружности: ");

//double diam;

//while (true)
//{
//    try
//    {
//        diam = Convert.ToInt16(Console.ReadLine());
//        break;
//    }
//    catch (Exception e)
//    {
//        Console.ForegroundColor = ConsoleColor.Red;
//        Console.WriteLine($"Ошибка: {e.Message}\nПопробуйте снова\n");
//        Console.ForegroundColor = ConsoleColor.White;
//        Console.WriteLine("Нажмите чтобы продолжить . . .");
//        Console.ReadKey();
//    }
//}

//Console.WriteLine($"Длинна - {Math.PI * diam:F2}");
//Console.WriteLine($"Площадь - {(Math.PI * diam * diam) / 4:F2}");

task("Участок леса имеет форму равнобочной трапеции. Вычислить по заданным\r\nсторонам ее периметр и площадь", 4);

double base_small;

while (true)
{
    try
    {
        base_small = Convert.ToInt16(Console.ReadLine());
        break;
    }
    catch (Exception e)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Ошибка: {e.Message}\nПопробуйте снова\n");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Нажмите чтобы продолжить . . .");
        Console.ReadKey();
    }
}

double base_large;

while (true)
{
    try
    {
        base_large = Convert.ToInt16(Console.ReadLine());
        break;
    }
    catch (Exception e)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Ошибка: {e.Message}\nПопробуйте снова\n");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Нажмите чтобы продолжить . . .");
        Console.ReadKey();
    }
}

double site;

while (true)
{
    try
    {
        site = Convert.ToInt16(Console.ReadLine());
        break;
    }
    catch (Exception e)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Ошибка: {e.Message}\nПопробуйте снова\n");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Нажмите чтобы продолжить . . .");
        Console.ReadKey();
    }
}

double height = Math.Sqrt(Math.Pow(site,2) - ( Math.Pow( ((base_large-base_small) / 2) ,2)) );

Console.WriteLine($"Периметр - {base_small + base_large + site * 2}");
Console.WriteLine($"Площадь - {((base_large + base_small) / 2) * height,2}");

task("Сколько секунд имеют сутки, неделя, год?", 5);

int second = 1;

int day = 1 * 60 * 60 * 24;
int week = day * 7;
int year = day * 365;
Console.WriteLine($"День - {day}\r\nНеделя - {week}\r\nГод - {year}");

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("Нажмите для завершения. . .");
Console.ForegroundColor = ConsoleColor.White;
Console.ReadKey();