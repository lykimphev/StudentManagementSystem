using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;
using StudentManagement_System.Models;
using System.Diagnostics;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Home";

            ViewBag.TotalStudents = await _context.TblStudent.CountAsync();
            ViewBag.TotalTeachers = await _context.TblTeacher.CountAsync();
            ViewBag.TotalGroups = await _context.TblGroup.CountAsync();
            ViewBag.TotalSubjects = await _context.TblSubject.CountAsync();
            ViewBag.TotalDegrees = await _context.TblDegree.CountAsync();
            ViewBag.TotalEnrollments = await _context.TblEnrollment.CountAsync();
            ViewBag.TotalRooms = await _context.TblRoom.CountAsync();
            ViewBag.TotalScores = await _context.TblScore.CountAsync();

            ViewBag.RecentStudents = await _context.TblStudent
                .OrderByDescending(s => s.ID)
                .Take(5)
                .ToListAsync();

            ViewBag.RecentEnrollments = await _context.TblEnrollment
                .Include(e => e.Student)
                .Include(e => e.Grade)
                .Include(e => e.Promotion)
                .OrderByDescending(e => e.Id)
                .Take(5)
                .ToListAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
