namespace Backend.Services.User.Interfaces
{
    using System.Threading.Tasks;
    using Backend.Models.Response;
    using Backend.Models.User;
    public interface IUserService
    {
        /// <summary>
        /// Create an user in the DB.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <returns>The new user identifier.</returns>
        Task<Response<User>> CreateAsync(User user);
    }
}