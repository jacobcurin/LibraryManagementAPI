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

        public Task<Book> AddAsync(Book book)
        {
            throw new NotImplementedException();
        }

        public Task<Book?> UpdateAsync(Book book)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
