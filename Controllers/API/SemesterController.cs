using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement_System.Dto.Request;
using StudentManagement_System.Service;
using StudentManagement_System.Service.Interface;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StudentManagement_System.Controllers.API
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [AutoValidateAntiforgeryToken]
    public class SemesterController : ControllerBase
    {
        private readonly ISemesterService _semesterService;
        public SemesterController(ISemesterService semesterService)
        {
            _semesterService = semesterService;
        }

        [HttpGet("GetAllSemester")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _semesterService.GetAllSemester();
            return Ok(new { success = true, data });
        }

        [HttpGet("GetSemesterById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                return Ok(await _semesterService.GetSemesterById(id));
            }catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChange([FromForm] SemesterReqDto req)
        {
            try
            {
                return Ok(await _semesterService.SaveChangeSemester(req));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new {message = ex.Message});
            }
        }

        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> DeleteSemester(int id)
        {
            try
            {
                return Ok(await _semesterService.DeleteSemester(id));
            }catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
