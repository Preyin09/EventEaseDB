using EventEaseDB.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class BookingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public BookingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var bookings = _context.Bookings
            .Include(b => b.Venue)
            .Include(b => b.Event);

        return View(await bookings.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "Name");
        ViewBag.EventId = new SelectList(_context.Events, "EventId", "Name");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Booking booking)
    {
        var conflict = _context.Bookings.Any(b =>
            b.VenueId == booking.VenueId &&
            b.BookingDate == booking.BookingDate);

        if (conflict)
        {
            ModelState.AddModelError("", "Venue already booked for this date.");
        }

        if (ModelState.IsValid)
        {
            _context.Add(booking);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.VenueId = new SelectList(_context.Venues, "VenueId", "Name", booking.VenueId);
        ViewBag.EventId = new SelectList(_context.Events, "EventId", "Name", booking.EventId);

        return View(booking);
    }
}