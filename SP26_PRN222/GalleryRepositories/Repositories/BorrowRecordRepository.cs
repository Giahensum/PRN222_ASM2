using GalleryBusiness.Data;
using GalleryBusiness.Models;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories.Repositories
{
    public class BorrowRecordRepository : IBorrowRecordRepository
    {
        private readonly AppDbContext _context;

        public BorrowRecordRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddBorrowRecord(BorrowRecord record)
        {
            _context.BorrowRecords.Add(record);
            _context.SaveChanges();
        }

        public List<BorrowRecord> GetRecordsByUserId(int userId)
        {
            return _context.BorrowRecords
                           .Include(br => br.Book)
                           .Include(br => br.User)
                           .Where(br => br.UserID == userId)
                           .ToList();
        }

        public List<BorrowRecord> GetAllRecords()
        {
            return _context.BorrowRecords
                           .Include(br => br.Book)
                           .Include(br => br.User)
                           .OrderByDescending(br => br.BorrowDate)
                           .ToList();
        }

        public BorrowRecord? GetRecordById(int id)
        {
            return _context.BorrowRecords.FirstOrDefault(br => br.ID == id);
        }

        public void UpdateBorrowRecord(BorrowRecord record)
        {
            _context.BorrowRecords.Update(record);
            _context.SaveChanges();
        }
    }
}