namespace HotelApi.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // "User" or "Admin"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class HotelEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public string Rating { get; set; } = "4.0";
    public string ImageUrl { get; set; } = string.Empty;
    public double ReviewScore { get; set; }
    public int LikesCount { get; set; }
    public string AmenitiesCsv { get; set; } = string.Empty;
}

public class Booking
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public HotelEntity? Hotel { get; set; }
    public int? UserId { get; set; }
    public User? User { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string GuestEmail { get; set; } = string.Empty;
    public string GuestPhone { get; set; } = string.Empty;
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Cancelled
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
