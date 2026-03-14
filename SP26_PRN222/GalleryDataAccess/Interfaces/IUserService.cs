using GalleryBusiness.Models;

namespace GalleryDataAccess.Interfaces
{
    public interface IUserService
    {
        User? Authenticate(string email, string password);
    }
}