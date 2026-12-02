using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

namespace Books_library
{
    public class Db
    {
        private readonly string _connectionString;

        public Db(string dbFileName)
        {
            _connectionString = $"Data Source={dbFileName};";
        }

        public bool AddBook(string title, string author, int year, double price)
        {
            try
            {
                using SqliteConnection connection = new SqliteConnection(_connectionString);
                connection.Open();

                string sql = "INSERT INTO Books (Title, Author, Year, Price) VALUES (@title, @author, @year, @price);";
                using SqliteCommand command = new SqliteCommand(sql, connection);

                command.Parameters.AddWithValue("@title", title);
                command.Parameters.AddWithValue("@author", author);
                command.Parameters.AddWithValue("@year", year);
                command.Parameters.AddWithValue("@price", price);

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при добавлении: {ex.Message}");
                return false;
            }
        }

        public List<Book> GetAllBooks()
        {
            var books = new List<Book>();
            try
            {
                using SqliteConnection connection = new SqliteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT Id, Title, Author, Year, Price FROM Books;";
                using SqliteCommand command = new SqliteCommand(sql, connection);
                using SqliteDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    books.Add(MapToBook(reader));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении: {ex.Message}");
            }
            return books;
        }

        public List<Book> FindByAuthor(string author)
        {
            var books = new List<Book>();
            try
            {
                using SqliteConnection connection = new SqliteConnection(_connectionString);
                connection.Open();

                string sql = "SELECT Id, Title, Author, Year, Price FROM Books WHERE Author LIKE @author;";
                using SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@author", $"%{author}%");

                using SqliteDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    books.Add(MapToBook(reader));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при поиске: {ex.Message}");
            }
            return books;
        }

        public bool UpdatePrice(int id, double newPrice)
        {
            try
            {
                using SqliteConnection connection = new SqliteConnection(_connectionString);
                connection.Open();

                string sql = "UPDATE Books SET Price = @price WHERE Id = @id;";
                using SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@price", newPrice);
                command.Parameters.AddWithValue("@id", id);

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении: {ex.Message}");
                return false;
            }
        }

        public bool DeleteBook(int id)
        {
            try
            {
                using SqliteConnection connection = new SqliteConnection(_connectionString);
                connection.Open();

                string sql = "DELETE FROM Books WHERE Id = @id;";
                using SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@id", id);

                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении: {ex.Message}");
                return false;
            }
        }

        private static Book MapToBook(SqliteDataReader reader)
        {
            return new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Author = reader.IsDBNull(2) ? "-" : reader.GetString(2),
                Year = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                Price = reader.IsDBNull(4) ? 0.0 : reader.GetDouble(4)
            };
        }
    }
}
