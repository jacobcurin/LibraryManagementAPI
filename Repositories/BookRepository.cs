using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using System.Text.Json;

namespace LibraryManagementAPI.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly string _filepath;

        public BookRepository(IWebHostEnvironment environment)
        {
            _filepath = Path.Combine(

                environment.ContentRootPath,
                "Data",
                "books.json"
                );
        }

        public async Task<List<Book>> GetAllAsync()
        {
            if (!File.Exists(_filepath))
            {
                return new List<Book>();
            }

            string json = await File.ReadAllTextAsync( _filepath );

            if (string.IsNullOrEmpty(json))
            {
                return new List<Book>();
            }

            List<Book>? books = JsonSerializer.Deserialize<List<Book>>(json);

            return books ?? new List<Book>();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            List<Book> books = await GetAllAsync();

            return books.FirstOrDefault(book => book.Id == id);
        }

        public async Task<Book> AddAsync(Book book)
        {
            List<Book> books = await GetAllAsync();

            book.Id = books.Count == 0
                ? 1
                : books.Max(b => b.Id) + 1;
            book.Available = book.Stock > 0;
            book.CreateAt = DateTime.UtcNow;

            books.Add(book);

            string json = JsonSerializer.Serialize(
                books,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            await File.WriteAllTextAsync( _filepath, json );

            return book;
        }

        public async Task<Book?> UpdateAsync(Book book)
        {
            List<Book> books = await GetAllAsync();
            
            Book? existingBook = books.FirstOrDefault(b => b.Id == book.Id);
            
            if (existingBook is null)
            {
                return null;
            }

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Genre = book.Genre;
            existingBook.Stock = book.Stock;
            existingBook.Available = book.Stock > 0;

            string json = JsonSerializer.Serialize(
                books,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            await File.WriteAllTextAsync(_filepath, json );

            return existingBook;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            List<Book> books = await GetAllAsync();

            Book? bookToDelete = books.FirstOrDefault(b => b.Id == id);

            if (bookToDelete is null)
            {
                return false;
            }

            books.Remove(bookToDelete);

            string json = JsonSerializer.Serialize(
                books,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            await File.WriteAllTextAsync(_filepath, json);

            return true;
        }
    }
}
