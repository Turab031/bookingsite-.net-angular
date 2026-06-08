using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelBooking.API.Data;
using HotelBooking.API.Models;

namespace HotelBooking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController : ControllerBase
    {
        private readonly HotelBookingDbContext _context;

        public HotelsController(HotelBookingDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Hotel>>> GetHotels([FromQuery] string? search)
        {
            var query = _context.Hotels.Include(h => h.Rooms).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(h => h.Location.Contains(search) || h.Name.Contains(search));
            }

            return await query.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Hotel>> GetHotel(int id)
        {
            var hotel = await _context.Hotels.Include(h => h.Rooms).FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null)
                return NotFound();

            return hotel;
        }
        
        [HttpPost("seed")]
        public async Task<IActionResult> Seed()
        {
            if (await _context.Hotels.AnyAsync()) return Ok("Already seeded");

            var hotel = new Hotel { Name = "Grand Plaza", Location = "New York", Description = "Luxury hotel located downtown.", Amenities = "Pool, Spa, Free WiFi", ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80" };
            hotel.Rooms.Add(new Room { Type = "Single", PricePerNight = 100, IsAvailable = true, ImageUrl = "https://images.unsplash.com/photo-1611892440504-42a792e24d32" });
            hotel.Rooms.Add(new Room { Type = "Double", PricePerNight = 150, IsAvailable = true, ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b" });

            var hotel2 = new Hotel { Name = "Ocean Resort", Location = "Miami", Description = "Beachfront resort with amazing views.", Amenities = "Private Beach, Bar, Gym", ImageUrl = "https://images.unsplash.com/photo-1571003123894-1f0594d2b5d9?ixlib=rb-4.0.3&auto=format&fit=crop&w=1000&q=80" };
            hotel2.Rooms.Add(new Room { Type = "Ocean View Suite", PricePerNight = 350, IsAvailable = true, ImageUrl = "https://images.unsplash.com/photo-1631049307264-da0ec9d70304" });

            _context.Hotels.AddRange(hotel, hotel2);
            await _context.SaveChangesAsync();
            return Ok("Seeded successfully");
        }
    }
}
