using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class YearsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public YearsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Years
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Year";
            var years = await _context.TblYear
                .Include(y => y.Promotion)
                .Include(y => y.Grade)
                .OrderBy(y => y.Id)
                .ToListAsync();
            return View(years);
        }
    }
}