using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class BuildingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BuildingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: Building
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Building";
            var buildings = await _context.TblBuilding.OrderBy(b => b.Id).ToListAsync();
            return View(buildings);
        }
    }
}
