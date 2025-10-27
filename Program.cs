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