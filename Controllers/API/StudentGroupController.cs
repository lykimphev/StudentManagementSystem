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
    public class StudentGroupController : ControllerBase
    {
        private readonly IStudentGroupService _studentGroupService;

        public StudentGroupController(IStudentGroupService studentGroupService)
        {
            _studentGroupService = studentGroupService;
        }

        [HttpGet("GetAllStudentGroup")]
        public async Task<IActionResult> GetAllStudentGroup()
        {
            var data = await _studentGroupService.GetAllStudentGroup();
            return Ok(new { success = true, data });
        }

        [HttpGet("GetStudentGroupById/{id}")]
        public async Task<IActionResult> GetStudentGroupById(int id)
        {
            try
            {
                return Ok(await _studentGroupService.GetStudentGroupById(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChange([FromForm] StudentGroupReqDto req)
        {
            try
            {
                return Ok(await _studentGroupService.SaveChangeStudentGroup(req));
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
                return Ok(await _studentGroupService.DeleteStudentGroup(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
