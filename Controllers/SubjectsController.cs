using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class SubjectsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SubjectsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Subjects
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Subject";
            var subjects = await _context.TblSubject
                .Include(s => s.SubjectGroup)
                .OrderBy(s => s.Id)
                .ToListAsync();
            return View(subjects);
        }
    }
}
