using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

class Program
{
    static List<Book> books = new List<Book>();
    static List<Author> authors = new List<Author>();
    static List<Category> categories = new List<Category>();
    static string booksFilePath = "books.json";
    static string authorsFilePath = "authors.json";
    static string categoriesFilePath = "categories.json";

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.GetEncoding(1251);
        Console.InputEncoding = System.Text.Encoding.GetEncoding(1251);

        LoadData(); // загрузка из файлов
        InitializeSampleData(); // если файлы пусты, добавить образцы

        // === Временные тесты ===
        //Book testBook = new Book { Id = 99, Title = "Тестовая книга", AuthorId = 1, CategoryId = 1, Year = 2023, Quantity = 5 };
        //books.Add(testBook);
        //System.Diagnostics.Debug.Assert(books.Contains(testBook), "Книга не добавилась");

        //var found = books.FirstOrDefault(b => b.Id == 99);
        //System.Diagnostics.Debug.Assert(found != null, "Книга с ID 99 не найдена");

        //books.RemoveAll(b => b.Id == 99);
        //System.Diagnostics.Debug.Assert(books.All(b => b.Id != 99), "Книга не удалилась");
        // === Конец тестов ===



        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n--- Управление каталогом книг ---");
            Console.WriteLine("1. Добавить книгу");
            Console.WriteLine("2. Показать все книги");
            Console.WriteLine("3. Найти книгу по ID");
            Console.WriteLine("4. Найти книги по названию");
            Console.WriteLine("5. Редактировать книгу");
            Console.WriteLine("6. Удалить книгу");
            Console.WriteLine("7. Показать всех авторов");
            Console.WriteLine("8. Показать все категории");
            Console.WriteLine("9. Сохранить и выйти");
            Console.Write("Выберите пункт: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddBook(); break;
                case "2": ShowAllBooks(); break;
                case "3": FindBookById(); break;
                case "4": FindBooksByTitle(); break;
                case "5": EditBook(); break;
                case "6": DeleteBook(); break;
                case "7": ShowAllAuthors(); break;
                case "8": ShowAllCategories(); break;
                case "9": SaveData(); exit = true; break;
                default: Console.WriteLine("Неверный выбор. Попрбуйте снова."); break;
            }
        }
    }

    static void InitializeSampleData()
    {
        if (authors.Count == 0)
        {
            authors.Add(new Author { Id = 1, FullName = "Лев Толстой", Country = "Россия" });
            authors.Add(new Author { Id = 2, FullName = "Фёдор Достоевский", Country = "Россия" });
            authors.Add(new Author { Id = 3, FullName = "Джордж Оруэлл", Country = "Великобритания" });
        }
        if (categories.Count == 0)
        {
            categories.Add(new Category { Id = 1, Name = "Роман", Description = "Художественная проза" });
            categories.Add(new Category { Id = 2, Name = "Фантастика", Description = "Научная фантастика и фэнтези" });
            categories.Add(new Category { Id = 3, Name = "Наука", Description = "Научная литература" });
        }
    }

    static void AddBook()
    {
        Console.WriteLine("\n--- Добавление новой книги ---");
        Book book = new Book();

        Console.Write("ID книги: ");
        book.Id = int.Parse(Console.ReadLine());

        Console.Write("Название: ");
        book.Title = Console.ReadLine();

        Console.WriteLine("Доступные авторы:");
        ShowAllAuthors();
        Console.Write("ID автора: ");
        book.AuthorId = int.Parse(Console.ReadLine());

        Console.WriteLine("Доступные категории:");
        ShowAllCategories();
        Console.Write("ID категории: ");
        book.CategoryId = int.Parse(Console.ReadLine());

        Console.Write("Год издания: ");
        book.Year = int.Parse(Console.ReadLine());

        Console.Write("Количество экземпляров: ");
        book.Quantity = int.Parse(Console.ReadLine());

        books.Add(book);
        Console.WriteLine("Книга добавлена.");
    }

    static void ShowAllBooks()
    {
        Console.WriteLine("\n--- Список всех книг ---");
        if (books.Count == 0)
        {
            Console.WriteLine("Книг нет.");
            return;
        }
        foreach (var book in books)
        {
            book.ShowInfo();
        }
    }

    static void FindBookById()
    {
        Console.Write("Введите ID книги: ");
        int id = int.Parse(Console.ReadLine());
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book != null)
            book.ShowInfo();
        else
            Console.WriteLine("Книга не найдена.");
    }

    static void FindBooksByTitle()
    {
        Console.Write("Введите часть названия: ");
        string titlePart = Console.ReadLine().ToLower();
        var found = books.Where(b => b.Title.ToLower().Contains(titlePart)).ToList();
        if (found.Count == 0)
            Console.WriteLine("Книги не найдены.");
        else
            foreach (var book in found)
                book.ShowInfo();
    }

    static void EditBook()
    {
        Console.Write("Введите ID книги для редактирования: ");
        int id = int.Parse(Console.ReadLine());
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book == null)
        {
            Console.WriteLine("Книга не найдена.");
            return;
        }

        Console.WriteLine("Оставьте поле пустым, чтобы не менять значение.");

        Console.Write($"Новое название ({book.Title}): ");
        string input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input)) book.Title = input;

        Console.Write($"Новый ID автора ({book.AuthorId}): ");
        input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input)) book.AuthorId = int.Parse(input);

        Console.Write($"Новый ID категории ({book.CategoryId}): ");
        input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input)) book.CategoryId = int.Parse(input);

        Console.Write($"Новый год издания ({book.Year}): ");
        input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input)) book.Year = int.Parse(input);

        Console.Write($"Новое количество экземпляров ({book.Quantity}): ");
        input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input)) book.Quantity = int.Parse(input);

        Console.WriteLine("Данные обновлены.");
    }

    static void DeleteBook()
    {
        Console.Write("Введите ID книги для удаления: ");
        int id = int.Parse(Console.ReadLine());
        int removed = books.RemoveAll(b => b.Id == id);
        if (removed > 0)
            Console.WriteLine("Книга удалена.");
        else
            Console.WriteLine("Книга не найдена.");
    }

    static void ShowAllAuthors()
    {
        Console.WriteLine("\n--- Авторы ---");
        foreach (var author in authors)
            author.ShowInfo();
    }

    static void ShowAllCategories()
    {
        Console.WriteLine("\n--- Категории ---");
        foreach (var cat in categories)
            cat.ShowInfo();
    }

    static void SaveData()
    {
        string jsonBooks = JsonSerializer.Serialize(books, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(booksFilePath, jsonBooks);

        string jsonAuthors = JsonSerializer.Serialize(authors, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(authorsFilePath, jsonAuthors);

        string jsonCategories = JsonSerializer.Serialize(categories, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(categoriesFilePath, jsonCategories);

        Console.WriteLine("Данные сохранены в файлы.");
    }

    static void LoadData()
    {
        if (File.Exists(booksFilePath))
        {
            string jsonBooks = File.ReadAllText(booksFilePath);
            books = JsonSerializer.Deserialize<List<Book>>(jsonBooks) ?? new List<Book>();
        }
        if (File.Exists(authorsFilePath))
        {
            string jsonAuthors = File.ReadAllText(authorsFilePath);
            authors = JsonSerializer.Deserialize<List<Author>>(jsonAuthors) ?? new List<Author>();
        }
        if (File.Exists(categoriesFilePath))
        {
            string jsonCategories = File.ReadAllText(categoriesFilePath);
            categories = JsonSerializer.Deserialize<List<Category>>(jsonCategories) ?? new List<Category>();
        }
    }
}

