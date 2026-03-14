using GalleryBusiness.Models;
using GalleryDataAccess.Interfaces;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryDataAccess.Services
{
    public class BorrowService : IBorrowService
    {
        private readonly IBorrowRecordRepository _borrowRepo;
        private readonly IBookRepository _bookRepo;

        public BorrowService(IBorrowRecordRepository borrowRepo, IBookRepository bookRepo)
        {
            _borrowRepo = borrowRepo;
            _bookRepo = bookRepo;
        }

        public bool BorrowBook(int userId, int bookId, out string message)
        {
            var book = _bookRepo.GetBookById(bookId);

            if (book == null || book.Quantity <= 0)
            {
                message = "Sách không tồn tại hoặc đã hết số lượng.";
                return false;
            }

            var userHistory = _borrowRepo.GetRecordsByUserId(userId);
            if (userHistory.Any(r => r.BookID == bookId && !r.Returned))
            {
                message = "Bạn đã mượn cuốn sách này và chưa trả.";
                return false;
            }

            var record = new BorrowRecord
            {
                UserID = userId,
                BookID = bookId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14),
                Returned = false
            };

            book.Quantity -= 1;
            _bookRepo.UpdateBook(book);
            _borrowRepo.AddBorrowRecord(record);

            message = "Mượn sách thành công!";
            return true;
        }

        public List<BorrowRecord> GetUserHistory(int userId)
        {
            return _borrowRepo.GetRecordsByUserId(userId);
        }

        public List<BorrowRecord> GetAllBorrowRecords()
        {
            return _borrowRepo.GetAllRecords();
        }
    }
}