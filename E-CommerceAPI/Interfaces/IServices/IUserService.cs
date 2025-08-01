using E_CommerceAPI.DTOs.User;
using E_CommerceAPI.models;

namespace E_CommerceAPI.Interfaces.IServices
{
    public interface IUserService
    {
        Task<ICollection<User>> GetAllUsers(int page, int pageSize);
        Task<User> GetUserById(int id);
        Task<User> CreateUser(UserCreateRequestDto dto);
        Task<User> UpdateUser(int id, UserUpdateRequestDto dto);
    }
}