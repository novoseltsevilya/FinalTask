using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace Task1
{
    class Program
    {
        static List<Book> books = new List<Book>();
        const string fileName = "books.json";

        static void Main(string[] args)
        {
            Load();

            while (true)
            {
                Console.WriteLine("\nВыберите один из пунктов ниже: ");
                Console.WriteLine("1 - Добавить книгу");
                Console.WriteLine("2 - Удалить книгу");
                Console.WriteLine("3 - Показать все книги");
                Console.WriteLine("4 - Поиск по автору");
                Console.WriteLine("5 - Поиск по жанру");
                Console.WriteLine("6 - Сортировать по году");
                Console.WriteLine("7 - Статистика по жанрам");
                Console.WriteLine("0 - Выход\n");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddBook();
                        break;
                    case "2":
                        RemoveBook();
                        break;
                    case "3":
                        ShowAll();
                        break;
                    case "4":
                        SearchByAuthor();
                        break;
                    case "5":
                        SearchByGenre();
                        break;
                    case "6":
                        SortByYear();
                        break;
                    case "7":
                        GenreStats();
                        break;
                    case "0":
                        Save();
                        Console.WriteLine("Выполняется выход...");
                        return;
                    default:
                        Console.WriteLine("Ошибка! Выбранного пункта не существует.");
                        break;
                }
            }
        }

        static void AddBook()
        {
            try
            {
                Console.Write("Название: ");
                string name = Console.ReadLine();

                Console.Write("Автор: ");
                string author = Console.ReadLine();

                Console.Write("Год: ");
                int year = Convert.ToInt32(Console.ReadLine());

                Console.Write("Жанр: ");
                string genre = Console.ReadLine();

                books.Add(new Book(name, author, year, genre));
                Console.WriteLine("Книга добавлена!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка! Год должен быть числом.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}.");
            }
        }

        static void RemoveBook()
        {
            Console.Write("Введите название книги: ");
            string name = Console.ReadLine();

            Book found = books
                .Where(b => b.Name.ToLower() == name.ToLower())
                .FirstOrDefault();

            if (found == null)
            {
                Console.WriteLine("Книга не найдена.");
            }
            else
            {
                books.Remove(found);
                Console.WriteLine("Книга удалена!");
            }
        }

        static void ShowAll()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}.");
            }
        }

        static void SearchByAuthor()
        {
            Console.Write("Введите автора: ");
            string author = Console.ReadLine();

            var result = books
                .Where(b => b.Author.ToLower() == author.ToLower())
                .ToList();

            if (result.Count == 0)
            {
                Console.WriteLine("Книги данного автора не найдены.");
                return;
            }

            Console.WriteLine($"\nНайдено книг: {result.Count}.");
            foreach (Book b in result)
                Console.WriteLine($"  {b}.");
        }

        static void SearchByGenre()
        {
            Console.Write("Введите жанр: ");
            string genre = Console.ReadLine();

            var result = books
                .Where(b => b.Genre.ToLower() == genre.ToLower())
                .ToList();

            if (result.Count == 0)
            {
                Console.WriteLine("Книги данного жанра не найдены.");
                return;
            }

            Console.WriteLine($"\nНайдено книг: {result.Count}.");
            foreach (Book b in result)
                Console.WriteLine($"  {b}.");
        }

        static void SortByYear()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            var sorted = books
                .OrderBy(b => b.Year)
                .ToList();

            foreach (Book b in sorted)
                Console.WriteLine($"  {b.Year} — {b}.");
        }

        static void GenreStats()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            var groups = books
                .GroupBy(b => b.Genre)
                .Select(g => new { Genre = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count);

            foreach (var g in groups)
                Console.WriteLine($"  {g.Genre}: {g.Count}.");
        }

        static void Save()
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
                };

                string json = JsonSerializer.Serialize(books, options);
                File.WriteAllText(fileName, json);
                Console.WriteLine($"Сохранено книг: {books.Count}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения: {ex.Message}.");
            }
        }

        static void Load()
        {
            if (!File.Exists(fileName))
            {
                Console.WriteLine("Файл не найден. Будет выполнено начало с пустого списка.");
                return;
            }

            try
            {
                string json = File.ReadAllText(fileName);
                var loaded = JsonSerializer.Deserialize<List<Book>>(json);

                if (loaded != null)
                {
                    books = loaded;
                    Console.WriteLine($"Загружено книг: {books.Count}.");
                }
            }
            catch (JsonException)
            {
                Console.WriteLine("Файл повреждён. Будет выполнено начало с пустого списка.");
                books = new List<Book>();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка в данных файла: {ex.Message}. Будет выполнено начало с пустого списка.");
                books = new List<Book>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки: {ex.Message}.");
                books = new List<Book>();
            }
        }
    }
}