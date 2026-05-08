using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // INDEX (redirect to Manage View)
        // =========================
        public IActionResult Index()
        {
            return RedirectToAction(nameof(DetailsView));
        }

        // =========================
        // MANAGE BOOKINGS (VIEW + SEARCH)
        // =========================
        public async Task<IActionResult> DetailsView(string? searchString)
        {
            var bookings = _context.BookingDetails.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                bookings = bookings.Where(b =>
                    b.EventName.Contains(searchString) ||
                    b.BookingID.ToString().Contains(searchString)
                );

                var results = await bookings.ToListAsync();

                if (!results.Any())
                {
                    ModelState.AddModelError("searchString", $"No bookings found for '{searchString}'.");
                }

                return View(results);
            }

            // Default: show all bookings, no error
            return View(await bookings.ToListAsync());
        }




        // =========================
        // DETAILS (redirect to Manage)
        // =========================
        public IActionResult Details(int id)
        {
            return RedirectToAction(nameof(DetailsView));
        }

        // =========================
        // CREATE (BOOKING FROM EVENT)
        // =========================
        public IActionResult Create(int? eventId)
        {
            ViewData["EventID"] = new SelectList(
                _context.Events.Include(e => e.Venue),
                "EventID",
                "EventName",
                eventId
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                ViewData["EventID"] = new SelectList(
                    _context.Events.Include(e => e.Venue),
                    "EventID",
                    "EventName",
                    booking.EventID
                );
                return View(booking);
            }

            // =========================
            // DOUBLE BOOKING VALIDATION
            // =========================
            var eventData = await _context.Events
                .FirstOrDefaultAsync(e => e.EventID == booking.EventID);

            if (eventData == null)
            {
                ModelState.AddModelError("", "Invalid event selected.");
                return View(booking);
            }

            bool isDoubleBooked = await _context.Bookings.AnyAsync(b =>
                b.VenueID == eventData.VenueID &&
                b.BookingDate.Date == booking.BookingDate.Date
            );

            if (isDoubleBooked)
            {
                ModelState.AddModelError("", "This venue is already booked for the selected date.");
                return View(booking);
            }

            booking.VenueID = eventData.VenueID;
            booking.BookingDate = DateTime.Now;

            _context.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(DetailsView));
        }

        // =========================
        // EDIT (via Manage View flow)
        // =========================
        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            ViewData["EventID"] = new SelectList(
                _context.Events.Include(e => e.Venue),
                "EventID",
                "EventName",
                booking.EventID
            );

            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.BookingID) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(booking);
            }

            var existing = await _context.Bookings.FindAsync(id);
            if (existing == null) return NotFound();

            // DOUBLE BOOKING CHECK (ON EDIT)
            var eventData = await _context.Events.FirstOrDefaultAsync(e => e.EventID == booking.EventID);

            bool isDoubleBooked = await _context.Bookings.AnyAsync(b =>
                b.BookingID != id &&
                b.VenueID == eventData.VenueID &&
                b.BookingDate.Date == booking.BookingDate.Date
            );

            if (isDoubleBooked)
            {
                ModelState.AddModelError("", "This venue is already booked for that date.");
                return View(booking);
            }

            existing.EventID = booking.EventID;
            existing.VenueID = eventData.VenueID;
            existing.BookingDate = booking.BookingDate;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(DetailsView));
        }

        // =========================
        // DELETE (RESTRICT LOGIC)
        // =========================
        public async Task<IActionResult> Delete(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Event)
                .ThenInclude(e => e.Venue)
                .FirstOrDefaultAsync(b => b.BookingID == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(DetailsView));
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(b => b.BookingID == id);
        }
    }
}