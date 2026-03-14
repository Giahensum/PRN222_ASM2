using GalleryBusiness.Models;

namespace GalleryDataAccess.Interfaces
{
    public interface ISessionService
    {
        Session CreateSession(User user);
        Session? GetSession(string sessionId);
        void DeleteSession(string sessionId);
    }
}
