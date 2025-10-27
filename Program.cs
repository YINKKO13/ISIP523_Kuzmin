using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;
using System.Linq;

public enum Genre
{
    Detective,
    Novel,
    Story,
    Comedy,
    Tradegy,
    Fantasy,
    Prose,
    Classic,
    Antiutopia
}
class Book
{
    public string ID { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public Genre Genre { get; set; }
    public int Date { get; set; }
    public int Price { get; set; }

    // Единственный конструктор
    public Book(string id, string title, string author, Genre genre, int date, int price)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("ID не может быть пустым.");
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Название не может быть пустым.");
        if (string.IsNullOrWhiteSpace(author)) throw new ArgumentException("Автор не может быть пустым.");
        if (price < 0) throw new ArgumentException("Цена не может быть отрицательной.");
        if (date < 0 || date > DateTime.Now.Year + 1) throw new ArgumentException("Год издания некорректен.");

        ID = id;
        Title = title.Trim();
        Author = author.Trim();
        Genre = genre;
        Date = date;
        Price = price;
    }

    public override string ToString()
    {
        return $"Код: {ID}\n" +
               $"Название: {Title}\n" +
               $"Автор: {Author}\n" +
               $"Жанр: {Genre}\n" +
               $"Год издания: {Date}\n" +
               $"Цена: {Price} руб.\n" +
               new string('-', 40);
    }
}
class Program
{
    private static List<Book> products = new List<Book>();
    private static int NextCodeNumber = 1;

    static void Main(string[] args)
    {
        InitializeTestData();

        while (true)
        {
            ShowMenu();
            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Add();
                        break;
                    case "2":
                        Delete();
                        break;
                    case "3":
                        Research();
                        break;
                    case "4":
                        Sort();
                        break;
                    case "5":
                        ShowCheapExpensive();
                        break;
                    case "6":
                        GroupBooksByAuthor();
                        break;
                    case "0":
                        Console.WriteLine("Выход из программы. До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Пожалуйста, выберите пункт от 0 до 6.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
            Console.Clear();
        }

        static void InitializeTestData()
        {
            products.Add(new Book(GenerateCode(), "Властелин колец", "Джон Р. Р. Толкин", Genre.Fantasy, 2023, 250));
            products.Add(new Book(GenerateCode(), "Вторая жизнь Уве", "Фредрик Бакман", Genre.Prose, 2021, 300));
            products.Add(new Book(GenerateCode(), "Убить пересмешника", "Харпер Ли", Genre.Classic, 1960, 200));
            products.Add(new Book(GenerateCode(), "Гордость и предубеждение", "Джейн Остен", Genre.Novel, 1813, 190));
            products.Add(new Book(GenerateCode(), "1984", "Джордж Оруэлл", Genre.Antiutopia, 1949, 350));

            // Обновляем счётчик кодов
            NextCodeNumber = products.Count + 1;
        }
        static string GenerateCode()
        {
            return NextCodeNumber++.ToString();
        }
        static void ShowMenu()
        {
            Console.WriteLine("=== УЧЁТ КНИГ В БИБЛИОТЕКЕ ===");
            Console.WriteLine("1. Добавить книгу");
            Console.WriteLine("2. Удалить книгу");
            Console.WriteLine("3. Поиск книги");
            Console.WriteLine("4. Отсортировать книги");
            Console.WriteLine("5. Показать самую дорогую и самую дешевую книги");
            Console.WriteLine("6. Сгруппировать книги по авторам и вывести количество книг каждого автора");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
        }