using GalleryBusiness.Data;
using GalleryBusiness.Models;
using GalleryRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories.Repositories
{
    public class SessionRepository : ISessionRepository
    {
        private readonly AppDbContext _context;

        public SessionRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddSession(Session session)
        {
            _context.Sessions.Add(session);
            _context.SaveChanges();
        }

        public Session? GetSessionById(string sessionId)
        {
            // Include User để lấy thông tin người dùng đang đăng nhập
            return _context.Sessions
                           .Include(s => s.User)
                           .FirstOrDefault(s => s.SessionID == sessionId);
        }

        public void DeleteSession(string sessionId)
        {
            var session = _context.Sessions.FirstOrDefault(s => s.SessionID == sessionId);
            if (session != null)
            {
                _context.Sessions.Remove(session);
                _context.SaveChanges();
            }
        }
    }
}