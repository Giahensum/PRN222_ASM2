using GalleryBusiness.Models;

namespace GalleryRepositories.Interfaces
{
    public interface ISessionRepository
    {
        void AddSession(Session session);
        Session? GetSessionById(string sessionId);
        void DeleteSession(string sessionId);
    }
}