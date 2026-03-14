using GalleryBusiness.Models;
using GalleryDataAccess.Interfaces;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public List<Book> GetAllBooks() => _bookRepository.GetAllBooks();
        public List<Book> SearchBooks(string keyword) => _bookRepository.SearchBooks(keyword);
        public Book? GetBookById(int id) => _bookRepository.GetBookById(id);
        public void UpdateBook(Book book) => _bookRepository.UpdateBook(book);
        public void DeleteBook(int id) => _bookRepository.DeleteBook(id);

        public bool AddBook(Book book, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
            {
                errorMessage = "Tiêu đề và tác giả không được để trống.";
                return false;
            }

            // Kiểm tra số lượng
            if (book.Quantity < 0)
            {
                errorMessage = "Số lượng không được nhỏ hơn 0.";
                return false;
            }

            // Kiểm tra ISBN duy nhất
            var existingBooks = _bookRepository.GetAllBooks();
            if (existingBooks.Any(b => b.ISBN == book.ISBN))
            {
                errorMessage = "Mã ISBN này đã tồn tại trong hệ thống.";
                return false;
            }

            _bookRepository.AddBook(book);
            return true;
        }
    }
}