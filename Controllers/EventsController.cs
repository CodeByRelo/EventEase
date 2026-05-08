using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Events
        public async Task<IActionResult> Index()
        {
            var events = _context.Events
                .Include(e => e.Venue)
                .Include(e => e.EventType);

            ViewBag.ErrorMessage = TempData["ErrorMessage"] as string;

            return View(await events.ToListAsync());
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var @event = await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (@event == null)
                return NotFound();

            return View(@event);
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "VenueName");
            ViewData["EventTypeID"] = new SelectList(_context.Set<EventType>(), "EventTypeID", "EventTypeName");

            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventID,EventName,EventDate,Description,VenueID,EventTypeID")] Event @event)
        {
            // Prevent past events
            if (@event.EventDate < DateTime.Now)
            {
                ModelState.AddModelError("", "Event date cannot be in the past.");
            }

            // Double booking validation (same venue + same date)
            if (@event.VenueID != null)
            {
                var exists = await _context.Events.AnyAsync(e =>
                    e.VenueID == @event.VenueID &&
                    e.EventDate.Date == @event.EventDate.Date);

                if (exists)
                {
                    ModelState.AddModelError("", "This venue is already booked for the selected date.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(@event);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "VenueName", @event.VenueID);
            ViewData["EventTypeID"] = new SelectList(_context.Set<EventType>(), "EventTypeID", "EventTypeName", @event.EventTypeID);

            return View(@event);
        }

        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var @event = await _context.Events.FindAsync(id);

            if (@event == null)
                return NotFound();

            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "VenueName", @event.VenueID);
            ViewData["EventTypeID"] = new SelectList(_context.Set<EventType>(), "EventTypeID", "EventTypeName", @event.EventTypeID);

            return View(@event);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventID,EventName,EventDate,Description,VenueID,EventTypeID")] Event @event)
        {
            if (id != @event.EventID)
                return NotFound();

            // Prevent past updates
            if (@event.EventDate < DateTime.Now)
            {
                ModelState.AddModelError("", "Event date cannot be in the past.");
            }

            // Double booking validation (exclude current event)
            if (@event.VenueID != null)
            {
                var exists = await _context.Events.AnyAsync(e =>
                    e.VenueID == @event.VenueID &&
                    e.EventDate.Date == @event.EventDate.Date &&
                    e.EventID != @event.EventID);

                if (exists)
                {
                    ModelState.AddModelError("", "This venue is already booked for the selected date.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(@event.EventID))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["VenueID"] = new SelectList(_context.Venues, "VenueID", "VenueName", @event.VenueID);
            ViewData["EventTypeID"] = new SelectList(_context.Set<EventType>(), "EventTypeID", "EventTypeName", @event.EventTypeID);

            return View(@event);
        }

        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var @event = await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (@event == null)
                return NotFound();

            return View(@event);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var @event = await _context.Events
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (@event == null)
                return NotFound();

            // Prevent deletion if bookings exist
            if (@event.Bookings != null && @event.Bookings.Any())
            {
                TempData["ErrorMessage"] = "Cannot delete event because it has active bookings.";
                return RedirectToAction(nameof(Index));
            }

            _context.Events.Remove(@event);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id)
        {
            return _context.Events.Any(e => e.EventID == id);
        }
    }
}