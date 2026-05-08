using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Home/Index
        public async Task<IActionResult> Index()
        {
            // Defensive check: ensure DbContext is available
            if (_context.Events == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Events' is null.");
            }

            // Load upcoming events (with Venue + EventType for richer UI)
            var events = await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.EventType)
                .Where(e => e.EventDate >= System.DateTime.Now)
                .OrderBy(e => e.EventDate)
                .ToListAsync();

            return View(events);
        }

        // Shortcut to Bookings dashboard
        public IActionResult Bookings()
        {
            return RedirectToAction("DetailsView", "Bookings");
        }

        // Shortcut to Events management
        public IActionResult ManageEvents()
        {
            return RedirectToAction("Index", "Events");
        }

        // Shortcut to Venues management
        public IActionResult ManageVenues()
        {
            return RedirectToAction("Index", "Venues");
        }
    }
}
