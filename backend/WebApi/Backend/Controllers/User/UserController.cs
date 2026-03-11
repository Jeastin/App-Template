namespace Backend.Controllers
{
    using Backend.Controllers.Base;
    using Backend.Models.Response;
    using Backend.Models.User;
    using Backend.Services.User;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System;
    using System.Threading.Tasks;

    [ApiController]
    [Route("api/users")]
    public class UsersController : BaseController
    {
        private readonly UserService userService;

        public UsersController(UserService userService)
        {
            this.userService = userService;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<Response<User>> Create([FromBody] User user)
        {
            try
            {
                return await userService.CreateAsync(user);
            }
            catch (Exception ex)
            {
                return this.HandleExceptions<User>();
            }
        }
    }
}