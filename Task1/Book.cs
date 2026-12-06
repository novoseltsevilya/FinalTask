using System;
namespace Task1
{
    public class Book
    {
        private string name;
        private string author;
        private int year;
        private string genre;

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название не может быть пустым.");
                name = value;
            }
        }

        public string Author
        {
            get
            {
                return author;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Автор не может быть пустым.");
                author = value;
            }
        }

        public int Year
        {
            get
            {
                return year;
            }
            set
            {
                if (value < 0 || value > 2026)
                    throw new ArgumentException($"Год должен быть от 0 до 2026.");
                year = value;
            }
        }

        public string Genre
        {
            get
            {
                return genre;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Жанр не может быть пустым.");
                genre = value;
            }
        }

        public Book() { }

        public Book(string name, string author, int year, string genre)
        {
            Name = name;
            Author = author;
            Year = year;
            Genre = genre;
        }

        public override string ToString()
        {
            return $"«{Name}» — {Author}, {Year}, {Genre}";
        }
    }
}