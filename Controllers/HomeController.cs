using Careers_wab_site.Data;
using Careers_wab_site.Models;
using Microsoft.AspNetCore.Mvc;

namespace Careers_wab_site.Controllers
{
    public class HomeController : Controller
    {
        private CareersDbContext _context { get; }
        public HomeController(CareersDbContext context)
        {
            _context=context;
        }
        public IActionResult Index()
        {
            List<Card>cards=_context.cards.ToList();
            return View(cards);
        }
    }
}
