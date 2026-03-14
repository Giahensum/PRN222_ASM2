using GalleryBusiness.Models;

namespace GalleryDataAccess.Interfaces
{
    public interface IBookService
    {
        List<Book> GetAllBooks();
        List<Book> SearchBooks(string keyword);
        Book? GetBookById(int id);
        bool AddBook(Book book, out string errorMessage);
        void UpdateBook(Book book);
        void DeleteBook(int id);
    }
}