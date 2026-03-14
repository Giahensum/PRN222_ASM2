using GalleryBusiness.Models;
using GalleryDataAccess.Interfaces;
using GalleryRepositories.Interfaces;

namespace GalleryDataAccess.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        // Tiêm IUserRepository vào qua constructor
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User? Authenticate(string email, string password)
        {
            // Ở đây có thể thêm logic mã hóa/giải mã mật khẩu nếu cần
            // Tạm thời gọi thẳng xuống Repository
            return _userRepository.GetUserByEmailAndPassword(email, password);
        }
    }
}