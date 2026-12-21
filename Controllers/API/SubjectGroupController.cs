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
    public class SubjectGroupController : ControllerBase
    {
        private readonly ISubjectGroupService _subjectGroupService;

        public SubjectGroupController(ISubjectGroupService subjectGroupService)
        {
            _subjectGroupService = subjectGroupService;
        }

        [HttpGet("GetAllSubjectGroup")]
        public async Task<IActionResult> GetAllSubjectGroup()
        {
            var data = await _subjectGroupService.GetAllSubjectGroup();
            return Ok(new { success = true, data });
        }

        [HttpGet("GetSubjectGroupById/{id}")]
        public async Task<IActionResult> GetSubjectGroupById(int id)
        {
            try
            {
                return Ok(await _subjectGroupService.GetSubjectGroupById(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChange([FromForm] SubjectGroupReqDto req)
        {
            try
            {
                return Ok(await _subjectGroupService.SaveChangeSubjectGroup(req));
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
                return Ok(await _subjectGroupService.DeleteSubjectGroup(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
