using GalleryBusiness.Models;

namespace GalleryDataAccess.Interfaces
{
    public interface IBorrowService
    {
        bool BorrowBook(int userId, int bookId, out string message);
        List<BorrowRecord> GetUserHistory(int userId);
        List<BorrowRecord> GetAllBorrowRecords();
    }
}