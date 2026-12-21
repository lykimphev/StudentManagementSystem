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
    public class DegreeController : ControllerBase
    {
        private readonly IDegreeService _degreeService;

        public DegreeController(IDegreeService degreeService)
        {
            _degreeService = degreeService;
        }

        [HttpGet("GetAllDegree")]
        public async Task<IActionResult> GetAllDegree()
        {
            var data = await _degreeService.GetAllDegree();
            return Ok(new { success = true, data });
        }

        [HttpGet("GetDegreeById/{id}")]
        public async Task<IActionResult> GetDegreeById(int id)
        {
            try
            {
                var result = await _degreeService.GetDegreeById(id);
                if (result == null)
                {
                    return NotFound("Degree not found");
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChange([FromForm] DegreeReqDto degreeRequest)
        {
            try
            {
                var result = await _degreeService.SaveChangeDegree(degreeRequest);
                return Ok(result);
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
        public async Task<IActionResult> DeleteDegree(int id)
        {
            try
            {
                var result = await _degreeService.DeleteDegree(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
