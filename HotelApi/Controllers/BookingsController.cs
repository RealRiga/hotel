using System.Security.Claims;
using HotelApi.Data;
using HotelApi.DTOs;
using HotelApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController(AppDbContext db) : ControllerBase
{
    private static BookingDto ToDto(Booking b) => new(
        b.Id,
        b.HotelId,
        b.Hotel?.Name ?? "Hotel",
        b.Hotel?.City ?? "",
        b.GuestName,
        b.GuestEmail,
        b.GuestPhone,
        b.CheckIn,
        b.CheckOut,
        b.TotalPrice,
        b.Status,
        b.CreatedAt
    );

    [HttpPost]
    public async Task<ActionResult<BookingDto>> Create(CreateBookingRequest req)
    {
        var hotel = await db.Hotels.FindAsync(req.HotelId);
        if (hotel is null) return NotFound(new { message = "Hotel not found." });

        if (string.IsNullOrWhiteSpace(req.GuestName) || string.IsNullOrWhiteSpace(req.GuestPhone))
            return BadRequest(new { message = "Guest name and phone number are required." });

        var nights = Math.Max(1, (req.CheckOut.Date - req.CheckIn.Date).Days);
        int? userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : null;

        var booking = new Booking
        {
            HotelId = hotel.Id,
            Hotel = hotel,
            UserId = userId,
            GuestName = req.GuestName.Trim(),
            GuestEmail = req.GuestEmail.Trim(),
            GuestPhone = req.GuestPhone.Trim(),
            CheckIn = req.CheckIn.Date,
            CheckOut = req.CheckOut.Date <= req.CheckIn.Date ? req.CheckIn.Date.AddDays(1) : req.CheckOut.Date,
            TotalPrice = hotel.PricePerNight * nights,
            Status = "Pending"
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        return Ok(ToDto(booking));
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<ActionResult<List<BookingDto>>> GetMyBookings()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = User.FindFirstValue(ClaimTypes.Email);
        int.TryParse(idStr, out var userId);

        var list = await db.Bookings
            .Include(b => b.Hotel)
            .Where(b => b.UserId == userId || (!string.IsNullOrEmpty(email) && b.GuestEmail.ToLower() == email.ToLower()))
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return Ok(list.Select(ToDto).ToList());
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<List<BookingDto>>> GetAll()
    {
        var list = await db.Bookings
            .Include(b => b.Hotel)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        return Ok(list.Select(ToDto).ToList());
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<BookingDto>> UpdateStatus(int id, UpdateBookingStatusRequest req)
    {
        var booking = await db.Bookings.Include(b => b.Hotel).FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null) return NotFound();

        var allowed = new[] { "Pending", "Confirmed", "Cancelled" };
        if (!allowed.Contains(req.Status))
            return BadRequest(new { message = "Status must be Pending, Confirmed, or Cancelled." });

        booking.Status = req.Status;
        await db.SaveChangesAsync();
        return Ok(ToDto(booking));
    }
}
