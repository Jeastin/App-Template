using Backend.Services.Custumer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Backend.Models.Custumer;

namespace Backend.Controllers.Custumers
{
    [ApiController]
    [Route("api/custumers")]
    public class CusturmerController : ControllerBase
    {
        private readonly CustumerService custumerService;

        public CusturmerController(CustumerService custumerService)
        {
            this.custumerService = custumerService;
        }

        [HttpGet]
        //[Authorize]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {
            var custumers = await custumerService.GetAll(pageNumber, pageSize);
            return Ok(custumers);
        }

        [HttpGet]
        [Route("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var custumer = await custumerService.GetById(id);
            if (custumer == null)
                return NotFound();
            return Ok(custumer);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Custumer custumer)
        {
            var createdCustumer = await custumerService.Create(custumer);
            return Ok(createdCustumer);
        }
        [HttpPut]
        [Route("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Custumer custumer)
        {
            var updatedCustumer = await custumerService.Update(id, custumer);
            if (updatedCustumer == null)
                return NotFound();
            return Ok(updatedCustumer);
        }
        [HttpDelete]
        [Route("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await custumerService.Delete(id);
            if (!deleted)
                return NotFound();
            return Ok(new { Message = "Custumer deleted successfully" });
        }

    }
}
