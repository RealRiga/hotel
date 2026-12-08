using HotelApi.Data;
using HotelApi.DTOs;
using HotelApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelsController(AppDbContext db) : ControllerBase
{
    private static HotelDto ToDto(HotelEntity h) => new(
        h.Id,
        h.Name,
        h.City,
        h.Area,
        h.PricePerNight,
        h.Rating,
        h.ImageUrl,
        h.ReviewScore,
        h.LikesCount,
        string.IsNullOrWhiteSpace(h.AmenitiesCsv)
            ? []
            : h.AmenitiesCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
    );

    [HttpGet]
    public async Task<ActionResult<List<HotelDto>>> GetAll(
        [FromQuery] string? city,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string? sort,
        [FromQuery] string? amenities)
    {
        var all = await db.Hotels.AsNoTracking().ToListAsync();
        IEnumerable<HotelEntity> query = all;

        if (!string.IsNullOrWhiteSpace(city))
        {
            var q = city.Trim();
            query = query.Where(h =>
                h.City.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                h.Area.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                h.Name.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        if (maxPrice is > 0)
            query = query.Where(h => h.PricePerNight <= maxPrice.Value);

        if (!string.IsNullOrWhiteSpace(amenities))
        {
            var required = amenities.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            query = query.Where(h =>
            {
                var hotelAmenities = h.AmenitiesCsv.Split(',', StringSplitOptions.TrimEntries);
                return required.All(a => hotelAmenities.Contains(a, StringComparer.OrdinalIgnoreCase));
            });
        }

        query = sort switch
        {
            "luxury" => query.Where(h => h.PricePerNight >= 200000).OrderByDescending(h => h.PricePerNight),
            "cheap" => query.Where(h => h.PricePerNight <= 80000).OrderBy(h => h.PricePerNight),
            "best" => query.Where(h => h.ReviewScore >= 8.5).OrderByDescending(h => h.ReviewScore),
            "popular" => query.Where(h => h.LikesCount >= 40000).OrderByDescending(h => h.LikesCount),
            _ => query.OrderByDescending(h => h.LikesCount)
        };

        return Ok(query.Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HotelDto>> GetById(int id)
    {
        var hotel = await db.Hotels.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id);
        return hotel is null ? NotFound() : Ok(ToDto(hotel));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<HotelDto>> Create(UpsertHotelRequest req)
    {
        var entity = new HotelEntity
        {
            Name = req.Name.Trim(),
            City = req.City.Trim(),
            Area = req.Area.Trim(),
            PricePerNight = req.PricePerNight,
            Rating = req.Rating,
            ImageUrl = req.ImageUrl,
            ReviewScore = req.ReviewScore,
            LikesCount = req.LikesCount,
            AmenitiesCsv = string.Join(",", req.Amenities)
        };

        db.Hotels.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToDto(entity));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<HotelDto>> Update(int id, UpsertHotelRequest req)
    {
        var entity = await db.Hotels.FindAsync(id);
        if (entity is null) return NotFound();

        entity.Name = req.Name.Trim();
        entity.City = req.City.Trim();
        entity.Area = req.Area.Trim();
        entity.PricePerNight = req.PricePerNight;
        entity.Rating = req.Rating;
        entity.ImageUrl = req.ImageUrl;
        entity.ReviewScore = req.ReviewScore;
        entity.LikesCount = req.LikesCount;
        entity.AmenitiesCsv = string.Join(",", req.Amenities);

        await db.SaveChangesAsync();
        return Ok(ToDto(entity));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Hotels.FindAsync(id);
        if (entity is null) return NotFound();

        db.Hotels.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
