using System;
using System.ComponentModel.DataAnnotations;

string o = Console.ReadLine();
int op = Convert.ToInt32(o); //Количество операций

string[] strings = new string[op];
int[] numbers = new int[op];

for (int i = 0; i < op; i++)//Заполнение массива и прием вводных данных
{
    string text = Console.ReadLine();
    string[] wan = text.Split(new char[] { ';' });
    strings[i] = wan[0];
    numbers[i] = Convert.ToInt32(wan[1]);
}

// Главное меню
int choice;
do
{
    Console.WriteLine("\n=== МЕНЮ ===");
    Console.WriteLine("1. Вывод данных");
    Console.WriteLine("2. Статистика (среднее, максимальное, минимальное, сумма)");
    Console.WriteLine("3. Сортировка по цене (пузырьковая сортировка)");
    Console.WriteLine("4. Конвертация валюты (пользователь вводит курс или выбирает из списка)");
    Console.WriteLine("5. Поиск по названию");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите пункт меню: ");

    if (!int.TryParse(Console.ReadLine(), out choice))
    {
        Console.WriteLine("Ошибка! Введите число от 0 до 5.");
        continue;
    }

    switch (choice)
    {
        case 1:
            Print(numbers, strings);
            break;
        case 2:
            Statist(numbers);
            break;
        case 3:
            SortArrays(numbers, strings);
            break;
        case 4:
            Converting(numbers);
            break;
        case 5:
            Research(strings, numbers);
            break;
        case 0:
            Console.WriteLine("До свидания!");
            break;
        default:
            Console.WriteLine("Неверный выбор! Введите число от 0 до 5.");
            break;
    }
} while (choice != 0);

//1. Вывод данных
static void Print(int[] numbers, string[] strings)
{
    foreach (string str in strings)
    {
        Console.WriteLine(str);
    }
    foreach (int number in numbers)
    {
        Console.WriteLine(number);
    }
}
