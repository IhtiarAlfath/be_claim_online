using ClaimOnline.Model;
using ClaimOnline.Service.Interface.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClaimOnline.Controllers
{
    [Route("api/claim-category")]
    [ApiController]
    [Authorize]
    public class ClaimCategoryController : Controller
    {
        private readonly IClaimCategoryService _service;
        private ILogger logger;

        public ClaimCategoryController(IClaimCategoryService service, ILogger<ClaimCategoryController> logger)
        {
            _service = service;
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll()
        {
            var result = new StandardResult();

            try
            {
                result = await _service.GetAll();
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
