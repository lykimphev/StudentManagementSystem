using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class ScoresController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ScoresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Scores
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Score";
            var scores = await _context.TblScore
                .Include(sc => sc.Semester).ThenInclude(s => s!.Year).ThenInclude(y => y!.Promotion)
                .Include(sc => sc.Semester).ThenInclude(s => s!.Year).ThenInclude(y => y!.Grade)
                .Include(sc => sc.StudentGroup).ThenInclude(sg => sg!.Group)
                .Include(sc => sc.StudentGroup).ThenInclude(sg => sg!.Student)
                .Include(sc => sc.Subject).ThenInclude(sub => sub!.SubjectGroup)
                .OrderBy(sc => sc.Id)
                .ToListAsync();
            return View(scores);
        }
    }
}
