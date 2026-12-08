namespace hotel.Models;

public record CityDestination(string Name, int HotelCount, string ImageUrl);

public record HotelDeal(
    string Name,
    string Location,
    decimal PricePerNight,
    string Rating,
    string ImageUrl
);

public record Hotel(
    int Id,
    string Name,
    string City,
    string Area,
    decimal PricePerNight,
    string Rating,
    string ImageUrl,
    double ReviewScore,
    int LikesCount,
    List<string> Amenities
);
public record FeaturedPlatform(string Name, string Url, string LogoUrl);

public sealed record AuthResponseDto(string Token, UserDto User);
public sealed record UserDto(int Id, string Name, string Email, string Role);
public sealed record LoginRequestDto(string Email, string Password);
public sealed record RegisterRequestDto(string Name, string Email, string Password);

public sealed record CreateBookingRequestDto(
    int HotelId,
    string GuestName,
    string GuestEmail,
    string GuestPhone,
    DateTimeOffset CheckIn,
    DateTimeOffset CheckOut);

public sealed record BookingDto(
    int Id,
    int HotelId,
    string HotelName,
    string City,
    string GuestName,
    string GuestEmail,
    string GuestPhone,
    DateTimeOffset CheckIn,
    DateTimeOffset CheckOut,
    decimal TotalPrice,
    string Status,
    DateTimeOffset CreatedAt);

public sealed record AdminStatsDto(
    int TotalHotels,
    int TotalUsers,
    int TotalBookings,
    int PendingBookings,
    decimal TotalRevenue);