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
    public class YearController : ControllerBase 
    {
        private readonly IYearService _yearService;
        public YearController(IYearService yearService)
        {
            _yearService = yearService;
        }

        [HttpGet("GetAllYear")]
        public async Task<IActionResult> GetAllYear()
        {
            var data = await _yearService.GetAllYear();
            return Ok(new {success = true, data});
        }

        [HttpGet("GetYearById/{id}")]
        public async Task<IActionResult> GetYearById(int id)
        {
            try
            {
                return Ok(await _yearService.GetYearById(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChangeYear([FromForm] YearReqDto req)
        {
            try
            {
                return Ok(await _yearService.SaveChangeYear(req));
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
        public async Task<IActionResult> DeleteYear(int id)
        {
            try
            {
                return Ok(await _yearService.DeleteYear(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
