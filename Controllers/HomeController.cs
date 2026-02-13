using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CmsPanel.Data;

namespace CmsPanel.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            ViewBag.TableCount = await _context.DynamicTables.CountAsync();
            ViewBag.ComponentCount = await _context.ComponentDefinitions.CountAsync();
            ViewBag.PageCount = await _context.Pages.CountAsync();
            ViewBag.LanguageCount = await _context.Languages.CountAsync();
            return View();
        }
    }
}
