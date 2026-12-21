using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class GradesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GradesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Grades
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Grade";
            var grades = await _context.TblGrade
                .Include(g => g.Degree)
                .OrderBy(g => g.Id)
                .ToListAsync();
            return View(grades);
        }
    }
}
