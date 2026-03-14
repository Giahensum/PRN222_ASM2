using GalleryBusiness.Models;

namespace GalleryRepositories.Interfaces
{
    public interface IBorrowRecordRepository
    {
        void AddBorrowRecord(BorrowRecord record);
        List<BorrowRecord> GetRecordsByUserId(int userId);
        List<BorrowRecord> GetAllRecords();
        BorrowRecord? GetRecordById(int id);
        void UpdateBorrowRecord(BorrowRecord record);
    }
}