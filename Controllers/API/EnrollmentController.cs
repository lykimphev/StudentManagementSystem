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
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        [HttpGet("GetAllEnrollment")]
        public async Task<IActionResult> GetAllEnrollment()
        {
            var data = await _enrollmentService.GetAllEnrollments();
            return Ok(new { success = true, data });
        }

        [HttpGet("GetEnrollmentById/{id}")]
        public async Task<IActionResult> GetEnrollmentById(int id)
        {
            try
            {
                return Ok(await _enrollmentService.GetEnrollmentById(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChange([FromForm] EnrollmentReqDto req)
        {
            try
            {
                return Ok(await _enrollmentService.SaveChangeEnrollment(req));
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
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            try
            {
                return Ok(await _enrollmentService.DeleteEnrollment(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}