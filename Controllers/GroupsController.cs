using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class GroupsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GroupsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Groups
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Group";
            var groups = await _context.TblGroup
                .Include(g => g.Semester).ThenInclude(s => s!.Year).ThenInclude(y => y!.Promotion)
                .Include(g => g.Semester).ThenInclude(s => s!.Year).ThenInclude(y => y!.Grade)
                .Include(g => g.Teacher)
                .Include(g => g.StudyTime)
                .Include(g => g.Room).ThenInclude(r => r!.Building)
                .OrderBy(g => g.Id)
                .ToListAsync();
            return View(groups);
        }
    }
}
