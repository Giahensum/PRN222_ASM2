using GalleryBusiness.Data;
using GalleryBusiness.Models;
using GalleryRepositories.Interfaces;

namespace GalleryRepositories.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public User? GetUserByEmailAndPassword(string email, string password)
        {
            // Tìm user khớp email và mật khẩu
            return _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        public User? GetUserById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.ID == id);
        }
    }
}