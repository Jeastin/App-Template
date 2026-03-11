namespace Backend.Services.Authentication
{
    using Backend.Models.User;
    using Backend.Repositories.User.Interfaces;
    using Backend.Services.Authentication.Interfaces;

    public class AuthService : IAuthService
    {
        private readonly IUserBAR _repository;

        public AuthService(IUserBAR repository)
        {
            _repository = repository;
        }

        /// <inheritdoc />
        public async Task<User?> ValidateUserAsync(string username, string password)
        {
            var user = await _repository.GetByUsernameAsync(username);
            if (user == null)
                return null;

            bool isValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            return isValid ? user : null;
        }

        /// <inheritdoc />
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
        }
    }
}