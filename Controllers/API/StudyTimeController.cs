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
    public class StudyTimeController : ControllerBase
    {
        private readonly IStudyTimeService _studyTimeService;
        public StudyTimeController(IStudyTimeService studyTimeService)
        {
            _studyTimeService = studyTimeService;
        }

        [HttpGet("GetAllStudyTime")]
        public async Task<IActionResult> GetAllStudyTime()
        {
            var data = await _studyTimeService.GetAllStudyTime();
            return Ok(new { success = true, data });
        }

        [HttpGet("GetStudyTimeById/{id}")]
        public async Task<IActionResult> GetStudyTimeById(int id)
        {
            try
            {
                return Ok(await _studyTimeService.GetStudyTimeById(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChange([FromForm] StudyTimeReqDto req)
        {
            try
            {
                return Ok(await _studyTimeService.SaveChangeStudyTime(req));
            }catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }catch (Exception ex)
            {
                return StatusCode(500, new {message = ex.Message});
            }
        }

        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                return Ok(await _studyTimeService.DeleteStudyTime(id));
            }catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
