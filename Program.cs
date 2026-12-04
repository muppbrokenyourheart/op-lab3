namespace lab3;

using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Diagnostics;
class Program
{
    static Stopwatch sw = new Stopwatch();
    static double TParse()
    {
        double x;
        while (!double.TryParse(Console.ReadLine(), out x))
        {
            Console.WriteLine("! ошибка ввода, повторно введите значение !");
        }
        return x;
    }
    static int IntegerTryParse()
    {
        int x;
        while (!int.TryParse(Console.ReadLine(), out x))
        {
            Console.WriteLine("! ошибка ввода, повторно введите значение !");
        }
        return x;
    }
    static double Function(double a, double b)
    {
        double f, numerator, denoimenator, fraction;
        const double p = Math.PI;
        numerator = Math.Sqrt(b + Math.Sin(a * (p / 100)));
        denoimenator = Math.Pow(Math.Cos(a * (p / 180)), 3);
        fraction = numerator / denoimenator;
        f = Math.Log(fraction, b);
        return f;
    }
    static void Guesser(double f)
    {
        const int maxCount = 3;
        int count = 1;
        double userAns;
        Console.WriteLine();
        Console.Write("Ваш ответ?   > ");
        userAns = TParse();
        while (count != maxCount)
        {
            if (f != userAns)
            {
                Console.WriteLine($"Вы неугадали, у вас еще {maxCount - count} попыток");
                Console.Write("Ваш ответ?   > ");
                userAns = TParse();
                count += 1;
            }
            else
            {
                Console.WriteLine("Вы угадали !!!");
                Console.WriteLine($"результат = {userAns:F2}", f);
            }
        }
        if (count == maxCount)
        {
            Console.WriteLine("--- Вы проиграли игра окончена ---");
        }
        else
        {
            Console.WriteLine("--- Вы выиграли игра окончена ---");
        }
    }
    static int ArrLength()
    {
        int N;
        System.Console.Write("введите длину массива   > ");
        while (true)
        {
            N = IntegerTryParse();
            if (N < 1)
            {
                System.Console.WriteLine("! ошибка массив не может быть равен нулю !");
            }
            else
            {
                return N;
            }
        }
    }
    static int[] ArrInit(int len)
    {
        int[] arr = new int[len];
        Random rnd = new Random();
        for (int i = 0; i < len; i++)
        {
            arr[i] = rnd.Next(-10, 10);
        }
        return arr;

    }
    static void ArrPrint(int[] arr, int len)
    {
        if (len > 10)
        {
            System.Console.WriteLine("! ошибка массив данной длины вывести не получится !");
        }
        else
        {
            // System.Console.WriteLine("ВАШ МАССИВ:");
            for (int i = 0; i < len; i++)
            {
                System.Console.Write($"{arr[i]} ");
            }
        }
        Console.WriteLine();
    }
    static int[] ArrClone(int[] arr)
    {
        int len = arr.Length;
        int[] arrClone = new int[len];
        // arr.CopyTo(arrClone, 0);
        for (int i = 0; i < len; i++)
        {
            arrClone[i] = arr[i];
        }
        return arrClone;
    }
    static int[] ArrSelectionSort(int[] arr)
    {
        int min;
        int help;
        int len = arr.Length;
        for (int i = 0; i < len - 1; i++)
        {
            min = i;
            for (int j = i + 1; j < len; j++)
            {
                if (arr[j] < arr[min])
                {
                    min = j;
                }
            }
            help = arr[i];
            arr[i] = arr[min];
            arr[min] = help;
        }
        return arr;
    }
    static int[] ArrShellSort(int[] arr)
    {
        int len = arr.Length;
        int help;
        for (int step = len / 2; step > 0; step /= 2)
        {
            for (int i = 0; i < len; i++)
            {
                help = arr[i];
                int j = i;
                while ((j >= step) && (arr[j - step] > help))
                {
                    arr[j] = arr[j - step];
                    j -= step;
                }
                arr[j] = help;
            }
        }
        return arr;
    }
    static void Block1()
    {
        bool localExitKey;
        double a = 0;
        double b = 0;
        double f;
        Console.WriteLine();
        Console.WriteLine("--- Угадайте значение функции ---");
        Console.WriteLine("Функция: f = logb(sqrt(b + sin(a)) / cos^3(a))");
        Console.WriteLine();
        localExitKey = true;
        while (localExitKey == true)
        {
            Console.Write("введите значение параметра A   > ");
            a = TParse();
            Console.Write("введите значение параметра B   > ");
            b = TParse();
            if ((b <= 0) || (b == 1))
            {
                Console.WriteLine();
                Console.WriteLine("! алгебраическая ошибка, основание логорифма должно быть больше нуля и не равно единице !");
                Console.WriteLine();
            }
            else if ((a >= 90) && (a <= 270))
            {
                Console.WriteLine();
                Console.WriteLine("! алгебраическая ошибка, аргумент логарифма должен быть больше нуля !");
                Console.WriteLine();
            }
            else
            {
                localExitKey = false;
            }
        }
        f = Function(a, b);
        Guesser(f);
        Console.ReadLine();
        Console.Clear();
    }
    static void Block2()
    {
        Console.WriteLine();
        Console.WriteLine("-------------------Автор-------------------");
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("-------------------------------------------");
        Console.WriteLine("-----------------00000000------------------");
        Console.WriteLine("----------------0000--0000-----------------");
        Console.WriteLine("--------------0000------0000---------------");
        Console.WriteLine("------------0000----------0000-------------");
        Console.WriteLine("----------0000--------------0000-----------");
        Console.WriteLine("--------0000------------------0000---------");
        Console.WriteLine("----0000--------------------------0000-----");
        Console.WriteLine("--0000------------------------------0000---");
        Console.WriteLine("----0000--------------------------0000-----");
        Console.WriteLine("------0000----------------------0000-------");
        Console.WriteLine("--------0000------------------0000---------");
        Console.WriteLine("----------0000--------------0000-----------");
        Console.WriteLine("------------0000----------0000-------------");
        Console.WriteLine("0-------------0000------0000--------------0");
        Console.WriteLine("00--------------0000--0000---------------00");
        Console.WriteLine("000--------------00000000---------------000");
        Console.WriteLine("0000000000000000000000000000000000000000000");
        Console.WriteLine("0000000000000000000000000000000000000000000");
        Console.WriteLine("000---------------000000----------------000");
        Console.WriteLine("00----------------000000-----------------00");
        Console.WriteLine("0-----------------000000------------------0");
        Console.WriteLine("------------------000000-------------------");
        Console.WriteLine("------------------000000-------------------");
        Console.WriteLine("------------------000000-------------------");
        Console.WriteLine("------------------000000-------------------");
        Console.WriteLine("------------------000000-------------------");
        Console.WriteLine("------------------000000-------------------");
        Console.WriteLine("------------------000000-------------------");
        Console.WriteLine("-----------------00000000------------------");
        Console.WriteLine("----------------0000000000-----------------");
        Console.WriteLine("------------000000000000000000-------------");
        Console.WriteLine("---------000000000000000000000000----------");
        Console.WriteLine("-------------------------------------------");

        Console.ReadLine();
        Console.Clear();
    }
    static void Block3()
    {
        Console.WriteLine();
        Console.WriteLine("--- Сортировка Массива---");
        int arrLen = ArrLength();
        int[] arr = ArrInit(arrLen);
        int[] arrClone = ArrClone(arr);
        Console.WriteLine();
        Console.WriteLine("оригинальный массив:");
        ArrPrint(arr, arrLen);
        Console.WriteLine("клонированный массив:");
        ArrPrint(arrClone, arrLen);
        sw.Start();
        arr = ArrSelectionSort(arr);
        sw.Stop();
        Console.WriteLine("массив отсортированный сортировкой выбором");
        ArrPrint(arr, arrLen);
        Console.WriteLine($"время сортировки   {sw.Elapsed.TotalMilliseconds:F4} мс");
        sw.Restart();
        arrClone = ArrShellSort(arrClone);
        sw.Stop();
        Console.WriteLine("массив отсортированный сортировкой шелла");
        ArrPrint(arrClone, arrLen);
        Console.WriteLine($"время сортировки   {sw.Elapsed.TotalMilliseconds:F4} мс");
        Console.WriteLine();
        Console.WriteLine("--- Сортировка Окончена---");
        Console.ReadLine();
        Console.Clear();

    }
    static bool Block4()
    {
        string exitKey;
        Console.WriteLine();
        Console.WriteLine("--- Завершить работу программы ---");
        Console.Write("Вы уверены? (д/н)   > ");
        exitKey = Console.ReadLine()!;
        while (true)
        {
            if (exitKey == "д")
            {
                return true;
            }
            else if (exitKey == "н")
            {
                return false;
            }
            else
            {
                Console.WriteLine("! ошибка введите еще раз !");
                exitKey = Console.ReadLine()!;
            }
        }
    }
    static void Main()
    {
        bool killKey = true;
        string key;

        while (killKey == true)
        {
            Console.WriteLine("==== Главное Меню ====");
            Console.WriteLine();
            Console.WriteLine("Отгадай ответ - 1\nОб авторе - 2\nСортировка массива - 3\nВыход - 4");
            Console.WriteLine();
            Console.WriteLine();
            Console.Write(">   ");
            key = Console.ReadLine();

            switch (key)
            {
                case "1":
                    Block1();
                    break;

                case "2":
                    Block2();
                    break;

                case "3":
                    Block3();
                    break;

                case "4":
                    if (Block4() == true)
                    {
                        killKey = false;
                    }
                    Console.Clear();
                    break;
                default:
                    Console.WriteLine("! ошибка нет такого пункта меню !");
                    Console.WriteLine();
                    break;
            }
        }
    }
}