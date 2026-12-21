using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class RoomsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public RoomsController(ApplicationDbContext context)
        {
            _context = context;
        }

        //GET: Rooms
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Room";
            var rooms = await _context.TblRoom
                .Include(b => b.Building)
                .OrderBy(b => b.Id)
                .ToListAsync();
            return View(rooms);
        }
    }
}
