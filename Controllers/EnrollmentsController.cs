using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Enrollments
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Enrollment";
            var enrollments = await _context.TblEnrollment
                .Include(e => e.Student)
                .Include(e => e.Grade)
                    .ThenInclude(g => g!.Degree)
                .Include(e => e.Promotion)
                    .ThenInclude(p => p!.Degree)
                .OrderBy(e => e.Id)
                .ToListAsync();
            return View(enrollments);
        }
    }
}