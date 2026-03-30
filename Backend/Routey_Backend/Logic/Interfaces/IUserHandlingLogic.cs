using Routey_Backend.Logic.DTO;
using Routey_Backend.Models;

namespace Routey_Backend.Logic.Interfaces
{
    public interface IUserHandlingLogic
    {
        Task CreateUserAsync(User user);
        Task DeleteUserAsync(string deleteId);
        Task<User> GetUserAsync(string id);
        Task<User> LoginAsync(string email, string password);
        Task UpdateUserAsync(User user);

        Task<User> GetUserByUserName(string userName);
        Task<bool> UpdateUserPreferencesAsync(string userId, UserPreferencesDTO preferences);
    }
}