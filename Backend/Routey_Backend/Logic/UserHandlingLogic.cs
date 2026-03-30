using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Routey_Backend.Logic.DTO;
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
        public async Task<User> GetUserByUserName(string userName)
        {
            if (userName != null)
            { 
                return await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            }
            else
            {
                throw new Exception("Username is required!");
            }
        }

        public async Task CreateUserAsync(User user)
        {
            if (user == null || string.IsNullOrEmpty(user.passwordHash))
                throw new Exception("User data or password is missing.");

            bool userExists = await _context.Users.AnyAsync(u => u.UserName == user.UserName || u.Email == user.Email);
            if (userExists)
                throw new Exception("Username or Email already exists!");

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.passwordHash);

            var tempUser = new User
            {
                Id = Guid.NewGuid().ToString(),
                Email = user.Email,
                UserName = user.UserName,
                passwordHash = hashedPassword
            };

            _context.Users.Add(tempUser);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            if (user == null || string.IsNullOrEmpty(user.Id))
                throw new Exception("User data is missing or ID is invalid.");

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

        public async Task<User> LoginAsync(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                throw new Exception("Email and password are required.");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                throw new Exception("Invalid email or password!");
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.passwordHash);

            if (isPasswordValid)
            {
                return user;
            }
            else
            {
                throw new Exception("Invalid email or password!");
            }
        }

        public async Task<bool> UpdateUserPreferencesAsync(string userId, UserPreferencesDTO preferences)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return false;
            }

            user.MaxWalkDistance = preferences.MaxWalkDistance ?? user.MaxWalkDistance;
            user.WalkSpeed = preferences.WalkSpeed ?? user.WalkSpeed;
            user.MaxTransfers = preferences.MaxTransfers ?? user.MaxTransfers;
            user.WheelChair = preferences.WheelChair ?? user.WheelChair;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
