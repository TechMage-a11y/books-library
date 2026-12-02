using System;
using System.Collections.Generic;

namespace Books_library
{
    static class Program
    {
        static void Main()
        {
            var db = new Db("Library.db");
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("Меню");
                Console.WriteLine("1. Добавить книгу");
                Console.WriteLine("2. Показать все книги");
                Console.WriteLine("3. Найти книги по автору");
                Console.WriteLine("4. Изменить цену книги");
                Console.WriteLine("5. Удалить книгу");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Название книги: ");
                        string title = Console.ReadLine() ?? "Без названия";

                        Console.Write("Автор: ");
                        string author = Console.ReadLine() ?? "Неизвестен";

                        Console.Write("Год издания: ");
                        int.TryParse(Console.ReadLine(), out int year);

                        Console.Write("Цена: ");
                        double.TryParse(Console.ReadLine(), out double price);

                        if (db.AddBook(title, author, year, price))
                            Console.WriteLine("Книга успешно добавлена.");
                        break;

                    case "2":
                        var allBooks = db.GetAllBooks();
                        PrintBooksTable(allBooks);
                        break;

                    case "3":
                        Console.Write("Введите имя или фамилию автора: ");
                        string searchAuthor = Console.ReadLine() ?? "";
                        var foundBooks = db.FindByAuthor(searchAuthor);
                        PrintBooksTable(foundBooks);
                        break;

                    case "4":
                        Console.Write("Введите ID книги: ");
                        int.TryParse(Console.ReadLine(), out int updateId);

                        Console.Write("Введите новую цену: ");
                        double.TryParse(Console.ReadLine(), out double newPrice);

                        if (db.UpdatePrice(updateId, newPrice))
                            Console.WriteLine($"Цена книги с ID={updateId} обновлена.");
                        else
                            Console.WriteLine($"Книга с ID={updateId} не найдена.");
                        break;

                    case "5":
                        Console.Write("Введите ID книги для удаления: ");
                        int.TryParse(Console.ReadLine(), out int deleteId);

                        if (db.DeleteBook(deleteId))
                            Console.WriteLine($"Книга с ID={deleteId} удалена.");
                        else
                            Console.WriteLine($"Книга с ID={deleteId} не найдена.");
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Неверный пункт меню. Попробуйте снова.");
                        break;
                }
            }
        }

        static void PrintBooksTable(List<Book> books)
        {
            Console.WriteLine("ID | Название | Автор | Год | Цена");

            if (books.Count == 0)
            {
                Console.WriteLine("Список пуст");
            }
            else
            {
                foreach (var book in books)
                {
                    Console.WriteLine($"{book.Id} | {book.Title} | {book.Author} | {book.Year} | {book.Price}");
                }
            }
        }

    }
}