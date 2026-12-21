using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class SemestersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SemestersController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: Semester
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Semester";
            var semester = await _context.TblSemester
                .Include(s => s.Year)
                    .ThenInclude(y => y!.Promotion)
                .Include(s => s.Year)
                    .ThenInclude(y => y!.Grade)
                .OrderBy(s => s.Id)
                .ToListAsync();
            return View(semester);

        }
    }
}
