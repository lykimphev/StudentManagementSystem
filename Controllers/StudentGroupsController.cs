using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class StudentGroupsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentGroupsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: StudentGroups
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "StudentGroup";
            var studentGroups = await _context.TblStudentGroup
                .Include(sg => sg.Group)
                .Include(sg => sg.Student)
                .OrderBy(sg => sg.Id)
                .ToListAsync();
            return View(studentGroups);
        }
    }
}
