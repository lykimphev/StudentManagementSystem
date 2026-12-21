using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Service.Interface;

namespace StudentManagement_System.Controllers.API
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [AutoValidateAntiforgeryToken]
    public class PromotionController : ControllerBase
    {
        private readonly IPromotionService _promotionService;

        public PromotionController(IPromotionService promotionService)
        {
            _promotionService = promotionService;
        }

        [HttpGet("GetAllPromotion")]
        public async Task<IActionResult> GetAllPromotion()
        {
            var data = await _promotionService.GetAllPromotion();
            return Ok(new { success = true, data });
        }

        [HttpGet("GetPromotionById/{id}")]
        public async Task<IActionResult> GetPromotionById(int id)
        {
            try
            {
                return Ok(await _promotionService.GetPromotionById(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChangePromotion([FromForm] PromotionReqDto req)
        {
            try
            {
                return Ok(await _promotionService.SaveChangePromotion(req));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> DeletePromotion(int id)
        {
            try
            {
                return Ok(await _promotionService.DeletePromotion(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
