namespace Backend.Services.Authentication.Interfaces
{
    using Backend.Models.User;
    public interface IJwtService
    {
        /// <summary>
        /// Generate a new access token.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <returns>The token.</returns>
        string GenerateToken(User user);
    }
}
