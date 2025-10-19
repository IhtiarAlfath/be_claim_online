using ClaimOnline.Data.Interface.Repositories;
using ClaimOnline.Model;
using ClaimOnline.Model.Entities;
using ClaimOnline.Service.Interface.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClaimOnline.Controllers
{
    [Route("api/claim")]
    [ApiController]
    [Authorize]
    public class ClaimController : Controller
    {
        private readonly IClaimService _service;
        private ILogger logger;

        public ClaimController(IClaimService service, ILogger<ClaimController> logger)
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
        [HttpGet("get-by-user-id/{userId}")]
        public async Task<IActionResult> GetByUserId(string userId)
        {
            var result = new StandardResult();

            try
            {
                result = await _service.GetByUserId(userId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                result.Success = false;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return Ok(result);
        }            
        
        [HttpGet("get-by-claim-id/{claimId}")]
        public async Task<IActionResult> GetByClaimId(int claimId)
        {
            var result = new StandardResult();

            try
            {
                result = await _service.GetByClaimId(claimId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                result.Success = false;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return Ok(result);
        }        
        
        [HttpPost("create")]
        public async Task<IActionResult> Crate(ClaimFilesRequest request)
        {
            var result = new StandardResult();

            try
            {
                result = await _service.CreateAsync(request);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                result.Success = false;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return Ok(result);
        }           
        
        [HttpPost("create-file/{claimId}")]
        public async Task<IActionResult> CreateFile(int claimId, List<FilesRequestDto> request)
        {
            var result = new StandardResult();

            try
            {
                result = await _service.CreateFileAsync(claimId, request);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                result.Success = false;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return Ok(result);
        }            

        [HttpDelete("delete-file/{fileId}")]
        public async Task<IActionResult> DeleteFile(int fileId)
        {
            var result = new StandardResult();

            try
            {
                result = await _service.DeleteFileAsync(fileId);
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
        public async Task<IActionResult> update(ClaimUpdateRequest request)
        {
            var result = new StandardResult();

            try
            {
                result = await _service.UpdateAsync(request);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                result.Success = false;
                result.Message = ex.InnerException?.Message ?? ex.Message;
            }

            return Ok(result);
        }        
        
        [HttpPut("update-status")]
        public async Task<IActionResult> updateStatus([FromBody] ClaimUpdateStatusRequest request)
        {
            var result = new StandardResult();

            try
            {
                result = await _service.UpdateStatusAsync(request);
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
