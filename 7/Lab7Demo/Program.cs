using System;
using System.Globalization;
using FloatLinkedList;

FloatSinglyLinkedList list = ReadListFromUser();

PrintList("Початковий список", list);

bool isRunning = true;

while (isRunning)
{
    ShowMenu();
    Console.Write("Оберіть дію: ");
    string? input = Console.ReadLine();
    Console.WriteLine();

    switch (input)
    {
        case "1":
            FindFirstNegative(list);
            break;
        case "2":
            ShowSumGreaterThanAverage(list);
            break;
        case "3":
            FloatSinglyLinkedList positives = list.GetPositiveElements();
            PrintList("Новий список із додатних елементів", positives);
            break;
        case "4":
            int removedNegativeCount = list.RemoveNegativeElements();
            Console.WriteLine("Кількість видалених від'ємних елементів: {0}", removedNegativeCount);
            PrintList("Поточний список після видалення всіх від'ємних елементів", list);
            break;
        case "0":
            isRunning = false;
            break;
        default:
            Console.WriteLine("Невірний вибір. Введіть число від 0 до 4.");
            break;
    }

    Console.WriteLine();
}

static FloatSinglyLinkedList ReadListFromUser()
{
    FloatSinglyLinkedList list = new();
    int count = ReadPositiveInteger("Введіть кількість елементів списку: ");

    for (int i = 0; i < count; i++)
    {
        float value = ReadFloat($"Введіть елемент {i + 1}: ");
        list.Add(value);
    }

    return list;
}

static int ReadPositiveInteger(string message)
{
    while (true)
    {
        Console.Write(message);
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int value) && value > 0)
        {
            return value;
        }

        Console.WriteLine("Помилка. Введіть ціле число більше нуля.");
    }
}

static float ReadFloat(string message)
{
    while (true)
    {
        Console.Write(message);
        string? input = Console.ReadLine()?.Replace(',', '.');

        if (float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
        {
            return value;
        }

        Console.WriteLine("Помилка. Введіть дійсне число.");
    }
}

static void ShowMenu()
{
    Console.WriteLine("Меню операцій зі списком:");
    Console.WriteLine("1 - Знайти перший від'ємний елемент списку");
    Console.WriteLine("2 - Знайти суму елементів, більших за середнє значення");
    Console.WriteLine("3 - Отримати новий список із додатних елементів");
    Console.WriteLine("4 - Видалити всі від'ємні елементи поточного списку");
    Console.WriteLine("0 - Завершити роботу з меню");
}

static void FindFirstNegative(FloatSinglyLinkedList list)
{
    int firstNegativeIndex = list.FindFirstNegativeIndex();

    if (list.TryFindFirstNegative(out float firstNegative))
    {
        Console.WriteLine("Перший від'ємний елемент: {0:F2}, індекс: {1}", firstNegative, firstNegativeIndex);
    }
    else
    {
        Console.WriteLine("У списку немає від'ємних елементів.");
    }
}

static void ShowSumGreaterThanAverage(FloatSinglyLinkedList list)
{
    float average = list.GetAverage();
    FloatSinglyLinkedList elements = list.GetElementsGreaterThanAverage();

    Console.WriteLine("Середнє значення елементів списку: {0:F2}", average);
    PrintList("Елементи, більші за середнє значення", elements, false);
    Console.WriteLine("Сума цих елементів: {0:F2}", list.SumGreaterThanAverage());
}

static void PrintList(string title, FloatSinglyLinkedList list, bool showCount = true)
{
    Console.Write("{0}: ", title);

    foreach (float value in list)
    {
        Console.Write("{0:F2} ", value);
    }

    Console.WriteLine();

    if (showCount)
    {
        Console.WriteLine("Кількість елементів: {0}", list.Count);
    }

    Console.WriteLine();
}
