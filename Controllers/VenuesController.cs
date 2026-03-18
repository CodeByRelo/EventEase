using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class VenuesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VenuesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ======================== LIST ========================

        // GET: Venues
        public async Task<IActionResult> Index()
        {
            var venues = await _context.Venues
                .OrderBy(v => v.VenueName)
                .ToListAsync();

            return View(venues);
        }

        // ======================== DETAILS ========================

        // GET: Venues/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var venue = await _context.Venues
                .FirstOrDefaultAsync(v => v.VenueID == id);

            if (venue == null)
                return NotFound();

            return View(venue);
        }

        // ======================== CREATE ========================

        // GET: Venues/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Venues/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Venue venue)
        {
            if (!ModelState.IsValid)
                return View(venue);

            _context.Add(venue);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ======================== EDIT ========================

        // GET: Venues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var venue = await _context.Venues.FindAsync(id);
            if (venue == null)
                return NotFound();

            return View(venue);
        }

        // POST: Venues/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Venue venue)
        {
            if (id != venue.VenueID)
                return NotFound();

            if (!ModelState.IsValid)
                return View(venue);

            var existingVenue = await _context.Venues.FindAsync(id);
            if (existingVenue == null)
                return NotFound();

            // Update only allowed fields
            existingVenue.VenueName = venue.VenueName;
            existingVenue.Location = venue.Location;
            existingVenue.Capacity = venue.Capacity;
            existingVenue.ImageURL = venue.ImageURL;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ======================== DELETE ========================

        // GET: Venues/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var venue = await _context.Venues
                .FirstOrDefaultAsync(v => v.VenueID == id);

            if (venue == null)
                return NotFound();

            return View(venue);
        }

        // POST: Venues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _context.Venues.FindAsync(id);
            if (venue != null)
                _context.Venues.Remove(venue);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ======================== HELPER ========================

        private bool VenueExists(int id)
        {
            return _context.Venues.Any(v => v.VenueID == id);
        }
    }
}