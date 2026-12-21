using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement_System.Data;

namespace StudentManagement_System.Controllers
{
    [Authorize]
    public class SubjectGroupsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SubjectGroupsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SubjectGroups
        public async Task<IActionResult> Index()
        {
            ViewData["Active"] = "SubjectGroup";
            var subjectGroups = await _context.TblSubjectGroup
                .OrderBy(sg => sg.Id)
                .ToListAsync();
            return View(subjectGroups);
        }
    }
}
