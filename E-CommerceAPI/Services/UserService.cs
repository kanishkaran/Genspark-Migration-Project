using E_CommerceAPI.DTOs.User;
using E_CommerceAPI.Interfaces.IServices;
using E_CommerceAPI.Interfaces.IUtils;
using E_CommerceAPI.models;
using E_CommerceAPI.Repositories;

namespace E_CommerceAPI.Services
{
    public class UserService : IUserService
    {
        private readonly UserRepository _userRepository;
        private readonly IEncryptionService _encryptionService;
        private readonly IConfiguration _configuration;

        public UserService(UserRepository userRepository,
                           IEncryptionService encryptionService,
                           IConfiguration configuration)
        {
            _userRepository = userRepository;
            _encryptionService = encryptionService;
            _configuration = configuration;
        }
        // Create / Register Users to the system
        public async Task<User> CreateUser(UserCreateRequestDto dto)
        {
            if (dto.UserName == null || dto.Password == null || dto.Role == null)
                throw new Exception("Please Provide valid values");

            if (dto.IsAdmin || dto.Role.ToLower() == "admin")
            {
                if (dto.AdminSecret == null)
                    throw new Exception("Provide Admin Key");

                var adminSecret = _configuration["Keys:AdminSecretKey"];
                if (!adminSecret!.Equals(dto.AdminSecret, StringComparison.CurrentCultureIgnoreCase))
                    throw new UnauthorizedAccessException("Admin Secret is Not Valid");
            }

            var user = await _userRepository.GetByUsernameAsync(dto.UserName);

            if (user != null)
                throw new Exception($"User with Username: {dto.UserName} already exists");

            var passwordHash = _encryptionService.EncryptPassword(dto.Password);

            var newUser = new User
            {
                UserName = dto.UserName,
                Password = passwordHash,
                Role = dto.Role
            };

            return await _userRepository.AddAsync(newUser);
        }

        // Get all users in a paginated manner
        public async Task<ICollection<User>> GetAllUsers(int page = 1, int pageSize = 10)
        {
            var users = await _userRepository.GetAllAsync();

            var paginated = users.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return paginated;
        }

        // Get User by thier User Id
        public Task<User> GetUserById(int id)
        {
            var user = _userRepository.GetByIdAsync(id);
            return user;
        }

        // Update User Role
        public async Task<User> UpdateUser(int id, UserUpdateRequestDto dto)
        {
            if (dto.RoleName.Equals("admin", StringComparison.CurrentCultureIgnoreCase))
                throw new UnauthorizedAccessException("Cannot Change Role to Admin");
            var user = await _userRepository.GetByIdAsync(id);

            user.Role = dto.RoleName;

            return await _userRepository.UpdateAsync(user.UserId, user);
        }
    }
}