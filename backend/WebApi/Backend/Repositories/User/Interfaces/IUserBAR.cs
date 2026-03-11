namespace Backend.Repositories.User.Interfaces
{
    using Backend.Models.User;
    public interface IUserBAR
    {
        /// <summary>
        /// Get the user by username.
        /// </summary>
        /// <param name="username">The username.</param>
        /// <returns>The User.</returns>
        Task<User?> GetByUsernameAsync(string username);

        /// <summary>
        /// Store the User in the DB.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <returns>The new user identifier.</returns>
        Task<int> CreateAsync(User user);
    }
}
