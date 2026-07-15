using nawab_sweets.Model_classes;
using nawab_sweets.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nawab_sweets.Services
{
    internal class AuthService
    {
        private readonly IUserRepository _userRepo;

        public AuthService(IUserRepository userRepo) => _userRepo = userRepo;

        public async Task<User> RegisterAsync(string username, string plainPassword, Role role)
        {
            var existing = await _userRepo.GetByUsernameAsync(username);
            if (existing != null)
                throw new InvalidOperationException($"Username '{username}' is already taken.");

            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(plainPassword),
                Role = role
            };

            user.UserId = await _userRepo.AddAsync(user);
            return user;
        }

       
        public async Task<User> LoginAsync(string username, string plainPassword)
        {
            var user = await _userRepo.GetByUsernameAsync(username);
            if (user == null) return null;

            bool valid = BCrypt.Net.BCrypt.Verify(plainPassword, user.PasswordHash);
            return valid ? user : null;
        }
    }
}
