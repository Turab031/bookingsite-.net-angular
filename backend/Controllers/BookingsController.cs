using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using HotelBooking.API.Data;
using HotelBooking.API.Models;

namespace HotelBooking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly HotelBookingDbContext _context;

        public BookingsController(HotelBookingDbContext context)
        {
            _context = context;
        }

        public class BookingRequest { public int RoomId { get; set; } public DateTime CheckIn { get; set; } public DateTime CheckOut { get; set; } }

        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequest request)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var room = await _context.Rooms.FindAsync(request.RoomId);
            if (room == null || !room.IsAvailable) return BadRequest(new { message = "Room not available" });

            var duration = (request.CheckOut - request.CheckIn).Days;
            if (duration <= 0) return BadRequest(new { message = "Invalid dates" });

            var token = "BKG-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

            var booking = new Booking
            {
                UserId = userId,
                RoomId = request.RoomId,
                CheckInDate = request.CheckIn,
                CheckOutDate = request.CheckOut,
                TotalPrice = room.PricePerNight * duration,
                BookingToken = token
            };

            room.IsAvailable = false;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return Ok(booking);
        }

        [HttpGet("my-bookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var bookings = await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r.Hotel)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return Ok(bookings);
        }
    }
}
