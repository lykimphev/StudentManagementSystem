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
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        [HttpGet("GetAllGroup")]
        public async Task<IActionResult> GetAllGroup()
        {
            var data = await _groupService.GetAllGroup();
            return Ok(new { success = true, data });
        }

        [HttpGet("GetGroupById/{id}")]
        public async Task<IActionResult> GetGroupById(int id)
        {
            try
            {
                return Ok(await _groupService.GetGroupById(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("SaveChange")]
        public async Task<IActionResult> SaveChange([FromForm] GroupReqDto req)
        {
            try
            {
                return Ok(await _groupService.SaveChangeGroup(req));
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
                return Ok(await _groupService.DeleteGroup(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
