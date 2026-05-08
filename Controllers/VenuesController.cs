using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEase.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace EventEase.Controllers
{
    public class VenuesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlobService _blobService;

        public VenuesController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _blobService = new BlobService(configuration); // Inject BlobService
        }

        // ======================== INDEX ========================

        public async Task<IActionResult> Index()
        {
            var venues = await _context.Venues
                .Include(v => v.Events)
                .OrderBy(v => v.VenueName)
                .ToListAsync();

            ViewBag.ErrorMessage = TempData["ErrorMessage"] as string;

            return View(venues);
        }

        // ======================== DETAILS ========================

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues
                .Include(v => v.Events)
                .FirstOrDefaultAsync(v => v.VenueID == id);

            if (venue == null) return NotFound();

            return View(venue);
        }

        // ======================== CREATE ========================

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Venue venue, IFormFile imageFile)
        {
            if (!ModelState.IsValid)
                return View(venue);

            if (imageFile != null && imageFile.Length > 0)
            {
                venue.ImageURL = await _blobService.UploadFileAsync(imageFile);
            }

            _context.Add(venue);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ======================== EDIT ========================

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues.FindAsync(id);
            if (venue == null) return NotFound();

            return View(venue);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Venue venue, IFormFile imageFile)
        {
            if (id != venue.VenueID) return NotFound();

            if (!ModelState.IsValid)
                return View(venue);

            var existingVenue = await _context.Venues.FindAsync(id);
            if (existingVenue == null) return NotFound();

            existingVenue.VenueName = venue.VenueName;
            existingVenue.Location = venue.Location;
            existingVenue.Capacity = venue.Capacity;
            existingVenue.Availability = venue.Availability;

            if (imageFile != null && imageFile.Length > 0)
            {
                existingVenue.ImageURL = await _blobService.UploadFileAsync(imageFile);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ======================== DELETE ========================

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues
                .Include(v => v.Events)
                .ThenInclude(e => e.Bookings)
                .FirstOrDefaultAsync(v => v.VenueID == id);

            if (venue == null) return NotFound();

            return View(venue);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _context.Venues
                .Include(v => v.Events)
                .ThenInclude(e => e.Bookings)
                .FirstOrDefaultAsync(v => v.VenueID == id);

            if (venue == null) return NotFound();

            // 🚨 POE RULE: prevent deletion if ANY bookings exist
            bool hasBookings = venue.Events.Any(e => e.Bookings.Any());

            if (hasBookings)
            {
                TempData["ErrorMessage"] =
                    "Cannot delete venue because it is linked to active bookings.";
                return RedirectToAction(nameof(Index));
            }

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
