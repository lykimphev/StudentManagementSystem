using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class TeachersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TeachersController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: Teacher
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Teacher";
            var teachers = await _context.TblTeacher.OrderBy(s => s.Id).ToListAsync();
            return View(teachers);
        }
    }
}
