using System.Threading.Tasks;

namespace Backend.Services.Authentication.Interfaces
{
    using Backend.Models.User;
    public interface IAuthService
    {
        /// <summary>
        /// Validate the user access.
        /// </summary>
        /// <param name="username">The username.</param>
        /// <param name="password">The password.</param>
        /// <returns>The User.</returns>
        Task<User?> ValidateUserAsync(string username, string password);

        /// <summary>
        /// Encrypt the password.
        /// </summary>
        /// <param name="password">The password.</param>
        /// <returns>The password hash.</returns>
        string HashPassword(string password);
    }
}