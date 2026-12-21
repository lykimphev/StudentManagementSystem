using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class PromotionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PromotionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Promotions
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "Promotion";
            var promotions = await _context.TblPromotion
                .Include(p => p.Degree)
                .OrderBy(p => p.Id)
                .ToListAsync();
            return View(promotions);
        }
    }
}
