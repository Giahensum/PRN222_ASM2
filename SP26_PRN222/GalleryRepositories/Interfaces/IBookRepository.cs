using GalleryBusiness.Models;

namespace GalleryRepositories.Interfaces
{
    public interface IBookRepository
    {
        List<Book> GetAllBooks();
        List<Book> SearchBooks(string keyword);
        Book? GetBookById(int id);
        void AddBook(Book book);
        void UpdateBook(Book book);
        void DeleteBook(int id);
    }
}