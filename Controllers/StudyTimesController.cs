using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class StudyTimesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public StudyTimesController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: StudyTime
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "StudyTime";
            var studytimes = await _context.TblStudyTime.OrderBy(s => s.Id).ToListAsync();
            return View(studytimes);
        }
    }
}
