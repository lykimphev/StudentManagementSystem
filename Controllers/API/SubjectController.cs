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
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        [HttpGet("GetAllSubject")]
        public async Task<IActionResult> GetAllSubject()
        {
            var data = await _subjectService.GetAllSubject();
            return Ok(new { success = true, data });
        }

        [HttpGet("GetSubjectById/{id}")]
        public async Task<IActionResult> GetSubjectById(int id)
        {
            try
            {
                return Ok(await _subjectService.GetSubjectById(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChange([FromForm] SubjectReqDto req)
        {
            try
            {
                return Ok(await _subjectService.SaveChangeSubject(req));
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
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                return Ok(await _subjectService.DeleteSubject(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
