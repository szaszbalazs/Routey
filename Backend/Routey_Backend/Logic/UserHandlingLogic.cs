using Microsoft.EntityFrameworkCore;
using Routey_Backend.Logic.Interfaces;
using Routey_Backend.Models;
using Routey_Backend.Repository;

namespace Routey_Backend.Logic
{
    public class UserHandlingLogic : IUserHandlingLogic
    {
        private readonly RouteyDB _context;
        public UserHandlingLogic(RouteyDB context)
        {
            _context = context;
        }

        public async Task<User> GetUserAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            var tempUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (tempUser != null)
            {
                return tempUser;
            }
            else
            {
                throw new Exception("User not found with this ID!");
            }
        }

        public async Task CreateUserAsync(User user)
        {
            var tempUser = new User
            {
                Email = user.Email,
                UserName = user.UserName,
                passwordHash = user.passwordHash,
                Id = Guid.NewGuid().ToString()
            };

            _context.Users.Add(tempUser);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            var existingUser = await GetUserAsync(user.Id);

            if (existingUser != null)
            {
                existingUser.Email = user.Email;
                existingUser.UserName = user.UserName;
                existingUser.passwordHash = user.passwordHash;

                _context.Users.Update(existingUser);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteUserAsync(string deleteId)
        {
            var userToDelete = await GetUserAsync(deleteId);

            if (userToDelete != null)
            {
                _context.Users.Remove(userToDelete);
                await _context.SaveChangesAsync();
            }
        }
    }
}
