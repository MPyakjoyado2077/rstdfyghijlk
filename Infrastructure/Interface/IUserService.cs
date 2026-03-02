using Domain.Entities;

namespace Infrastructure.Interface;

public interface IUserService
{
    Task<int> CreateUserAsync(Users users);
    Task<List<Users>> GetAllUsersAsync();
       Task<List<Users>> GetAllUsersByRegDateAsync();
    Task<Users> GetUserByIdAsync(int id);
    Task<int> UpdateUserAsync(Users users);
    Task<int> DeleteUserAsync(int id);
    Task<UserPostDTO> GetPostUserLikeByIdAsync(int userId);
}
