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
    public class GradeController : ControllerBase
    {
        private readonly IGradeService _gradeService;
        public GradeController(IGradeService gradeService)
        {
            _gradeService = gradeService;
        }

        [HttpGet("GetAllGrade")]
        public async Task<IActionResult> GetAllGrade()
        {
            var data = await _gradeService.GetAllGrade();
            return Ok(new { success = true, data });
        }

        [HttpGet("GetGradeById/{id}")]
        public async Task<IActionResult> GetGradeById(int id)
        {
            try
            {
                return Ok(await _gradeService.GetGradeById(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChange([FromForm] GradeReqDto gradeReqDto)
        {
            try
            {
                return Ok(await _gradeService.SaveChangeGrade(gradeReqDto));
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
        public async Task<IActionResult> DeleteGrade(int id)
        {
            try
            {
                return Ok(await _gradeService.DeleteGrade(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}