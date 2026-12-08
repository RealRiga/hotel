using HotelApi.Data;
using HotelApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController(AppDbContext db) : ControllerBase
{
    [HttpGet("stats")]
    public async Task<ActionResult<AdminStatsDto>> GetStats()
    {
        var totalHotels = await db.Hotels.CountAsync();
        var totalUsers = await db.Users.CountAsync();
        var totalBookings = await db.Bookings.CountAsync();
        var pendingBookings = await db.Bookings.CountAsync(b => b.Status == "Pending");
        var totalRevenue = await db.Bookings
            .Where(b => b.Status != "Cancelled")
            .SumAsync(b => (decimal?)b.TotalPrice) ?? 0m;

        return Ok(new AdminStatsDto(totalHotels, totalUsers, totalBookings, pendingBookings, totalRevenue));
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<UserDto>>> GetUsers()
    {
        var users = await db.Users
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Role))
            .ToListAsync();

        return Ok(users);
    }
}
