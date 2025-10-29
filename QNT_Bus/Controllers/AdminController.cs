using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QNT_Bus.Attributes;
using QNT_Bus.Data;
using QNT_Bus.Models;

namespace QNT_Bus.Controllers
{
    [Authorize("Admin")]
    public class AdminController : Controller
    {
        private readonly QNTBusDbContext _context;

        public AdminController(QNTBusDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var stats = new
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalBookings = await _context.Bookings.CountAsync(),
                TotalTrips = await _context.Trips.CountAsync(),
                TotalBuses = await _context.Buses.CountAsync(),
                TotalRevenue = await _context.Transactions
                    .Where(t => t.PaymentStatus == "ThànhCông")
                    .SumAsync(t => t.Amount)
            };

            ViewBag.Stats = stats;
            return View();
        }

        // CRUD Khách hàng
        public async Task<IActionResult> Customers()
        {
            var customers = await _context.Users.ToListAsync();
            return View(customers);
        }

        // CRUD Xe
        public async Task<IActionResult> Buses()
        {
            var buses = await _context.Buses
                .Include(b => b.BusType)
                .ToListAsync();
            return View(buses);
        }

        // CRUD Loại xe
        public async Task<IActionResult> BusTypes()
        {
            var busTypes = await _context.BusTypes.ToListAsync();
            return View(busTypes);
        }

        // CRUD Tuyến
        public async Task<IActionResult> Routes()
        {
            var routes = await _context.Routes
                .Include(r => r.OriginStation)
                .Include(r => r.DestinationStation)
                .ToListAsync();
            return View(routes);
        }

        // CRUD Chuyến
        public async Task<IActionResult> Trips()
        {
            var trips = await _context.Trips
                .Include(t => t.Route)
                .Include(t => t.Bus)
                .Include(t => t.Driver)
                .ToListAsync();
            return View(trips);
        }

        // Bookings Management
        public async Task<IActionResult> Bookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Trip)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
            return View(bookings);
        }
    }
}

