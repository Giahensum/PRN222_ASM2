using GalleryBusiness.Models;
using GalleryDataAccess.Interfaces;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepo;

        public SessionService(ISessionRepository sessionRepo)
        {
            _sessionRepo = sessionRepo;
        }

        public Session CreateSession(User user)
        {
            var session = new Session
            {
                SessionID = Guid.NewGuid().ToString(),
                UserID = user.ID,
                Role = user.Role,
                ExpiresAt = DateTime.Now.AddHours(8) // Session hết hạn sau 8 giờ
            };
            _sessionRepo.AddSession(session);
            return session;
        }

        public Session? GetSession(string sessionId)
        {
            var session = _sessionRepo.GetSessionById(sessionId);
            // Kiểm tra session còn hiệu lực không
            if (session != null && session.ExpiresAt > DateTime.Now)
                return session;
            return null;
        }

        public void DeleteSession(string sessionId)
        {
            _sessionRepo.DeleteSession(sessionId);
        }
    }
}
