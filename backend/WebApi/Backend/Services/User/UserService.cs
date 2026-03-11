using Backend.Repositories.User;
using BCrypt.Net;
using System;
using System.Threading.Tasks;

namespace Backend.Services.User
{
    using Backend.Models.Response;
    using Backend.Models.User;
    using Backend.Repositories.User.Interfaces;
    using Backend.Services.User.Interfaces;

    public class UserService : IUserService
    {
        private readonly IUserBAR _userRepository;

        public UserService(IUserBAR userRepository)
        {
            _userRepository = userRepository;
        }

        /// <inheritdoc />
        public async Task<Response<User>> CreateAsync(User user)
        {
            Response<User> response = new();

            if (string.IsNullOrWhiteSpace(user.Username))
            {
               response.AddMessage("Username is required", MessageType.SystemError);
               return response;
            }

            if (string.IsNullOrWhiteSpace(user.Password))
            {
                response.AddMessage("Password is required", MessageType.SystemError);
                return response;
            }

            // Check duplicate username
            var existingUser =
                await _userRepository.GetByUsernameAsync(user.Username);

            if (existingUser != null)
            {
                throw new Exception("Username is required");
                response.AddMessage("Username already exists", MessageType.SystemError);
                return response;
            }

            // Hash password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password, workFactor: 12);

            user.Password = null; 
            user.Active = true;

            var id = await _userRepository.CreateAsync(user);
            user.Id = id;

            response.Data = user;

            return response;
        }
    }
}