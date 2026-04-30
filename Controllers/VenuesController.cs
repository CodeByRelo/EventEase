using System;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEase.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace EventEase.Controllers
{
    public class VenuesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        private readonly string _connectionString;
        private readonly string _containerName = "images";

        public VenuesController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;

            // Get the Azure Blob Storage connection string from appsettings.json
            _connectionString = _configuration.GetConnectionString("AzureBlobStorage");
        }

        // ======================== LIST ========================

        public async Task<IActionResult> Index()
        {
            var venues = await _context.Venues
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
            if (!ModelState.IsValid) return View(venue);

            // Upload image to Azure if provided
            if (imageFile != null && imageFile.Length > 0)
            {
                venue.ImageURL = await UploadImageToAzure(imageFile);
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

            if (!ModelState.IsValid) return View(venue);

            var existingVenue = await _context.Venues.FindAsync(id);
            if (existingVenue == null) return NotFound();

            // Update properties
            existingVenue.VenueName = venue.VenueName;
            existingVenue.Location = venue.Location;
            existingVenue.Capacity = venue.Capacity;

            // Only update image if a new file is uploaded
            if (imageFile != null && imageFile.Length > 0)
            {
                existingVenue.ImageURL = await UploadImageToAzure(imageFile);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ======================== DELETE ========================

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues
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

            bool hasBookings = venue.Events.Any(e => e.Bookings.Any());

            if (hasBookings)
            {
                TempData["ErrorMessage"] = "Cannot delete venue because it has active bookings.";
                return RedirectToAction(nameof(Index));
            }

            _context.Venues.Remove(venue);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ======================== AZURE UPLOAD HELPER ========================

        private async Task<string> UploadImageToAzure(IFormFile file)
        {
            var blobServiceClient = new BlobServiceClient(_connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);

            // Ensure container exists
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            // Unique filename
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var blobClient = containerClient.GetBlobClient(fileName);

            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, true);
            }

            return blobClient.Uri.ToString();
        }

        // ======================== HELPER ========================

        private bool VenueExists(int id)
        {
            return _context.Venues.Any(v => v.VenueID == id);
        }
    }
}