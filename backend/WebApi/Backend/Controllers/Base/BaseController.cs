using Backend.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers.Base
{
    using Backend.Models.Response;
    public abstract class BaseController : ControllerBase
    {
        /// <summary>
        /// Handles the exceptions.
        /// </summary>
        /// <param name="response">The response.</param>
        public Response HandleExceptions()
        {
            Response response = new Response();
            response.OperationSuccess = false;
            response.AddMessage("Unable to process, please contact support.", MessageType.SystemError);
            return response;
        }

        /// <summary>
        /// Genera un Response<T> con OperationSuccess = false y mensaje de error.
        /// </summary>
        /// <typeparam name="T">Tipo de datos que debe devolver el método.</typeparam>
        /// <param name="message">Mensaje opcional.</param>
        /// <returns>Response con error.</returns>
        protected Response<T> HandleExceptions<T>(string? message = null)
        {
            var response = new Response<T>();
            response.OperationSuccess = false;
            response.AddMessage("Unable to process, please contact support.", MessageType.SystemError);
            return response;
        }

    }
}
