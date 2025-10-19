using ClaimOnline.Model;
using ClaimOnline.Model.Entities;
using ClaimOnline.Service.Interface.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClaimOnline.Controllers
{
    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class UserController : Controller
    {
        private readonly IUserService _service;
        private ILogger logger;

        public UserController(IUserService service, ILogger<UserController> logger)
        {
            _service = service;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            var result = new StandardResult();

            try
            {
                result = await _service.GetAllUser();
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                result.Success = false;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return Ok(result);
        }
        
        [HttpPut("update")]
        public async Task<IActionResult> updateUser(Auth req)
        {
            var result = new StandardResult();

            try
            {
                result = await _service.UpdateUser(req);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                result.Success = false;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return Ok(result);
        }

        [HttpGet("get-all-role")]
        public async Task<IActionResult> GetAllUserRole()
        {
            var result = new StandardResult();

            try
            {
                result = await _service.GetAllUserRole();
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                result.Success = false;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return Ok(result);
        }

    }
}
