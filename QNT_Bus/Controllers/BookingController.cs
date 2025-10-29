using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QNT_Bus.Attributes;
using QNT_Bus.Data;
using QNT_Bus.Helpers;
using QNT_Bus.Models;
using QNT_Bus.Services;

namespace QNT_Bus.Controllers
{
    [Authorize("Customer", "Admin")]
    public class BookingController : Controller
    {
        private readonly QNTBusDbContext _context;
        private readonly IAuthService _authService;

        public BookingController(QNTBusDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            var routes = await _context.Routes
                .Include(r => r.OriginStation)
                .Include(r => r.DestinationStation)
                .Where(r => r.IsActive)
                .ToListAsync();
            return View(routes);
        }

        public async Task<IActionResult> SearchTrips(int routeId, DateTime date)
        {
            var trips = await _context.TripSchedules
                .Include(ts => ts.Trip)
                .ThenInclude(t => t.Route)
                .ThenInclude(r => r.OriginStation)
                .Include(ts => ts.Trip)
                .ThenInclude(t => t.Route)
                .ThenInclude(r => r.DestinationStation)
                .Include(ts => ts.Trip)
                .ThenInclude(t => t.Bus)
                .ThenInclude(b => b.BusType)
                .Where(ts => ts.Trip.RouteId == routeId && ts.ScheduleDate.Date == date.Date && ts.Status == "CònTrống")
                .ToListAsync();

            return View(trips);
        }

        public async Task<IActionResult> History()
        {
            var userId = _authService.GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var bookings = await _context.Bookings
                .Include(b => b.Trip)
                .ThenInclude(t => t.Route)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(bookings);
        }
    }
}

