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

        public Task<List<Book>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Book?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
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
