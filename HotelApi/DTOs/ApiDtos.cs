namespace HotelApi.DTOs;

/// <summary>Registration payload for a new hotel customer.</summary>
public sealed record RegisterRequest(string Name, string Email, string Password);

/// <summary>Login payload for an existing hotel customer or administrator.</summary>
public sealed record LoginRequest(string Email, string Password);

/// <summary>Public customer information returned by the API.</summary>
public sealed record UserDto(int Id, string Name, string Email, string Role);

/// <summary>Authentication result containing a JWT and the authenticated customer.</summary>
public sealed record AuthResponse(string Token, UserDto User);

/// <summary>A hotel returned to customers and administrators.</summary>
public sealed record HotelDto(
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

/// <summary>Payload for creating or updating a hotel.</summary>
public sealed record UpsertHotelRequest(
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

/// <summary>Payload for creating a hotel booking.</summary>
public sealed record CreateBookingRequest(
    int HotelId,
    string GuestName,
    string GuestEmail,
    string GuestPhone,
    DateTime CheckIn,
    DateTime CheckOut
);

/// <summary>A hotel booking returned to customers and administrators.</summary>
public sealed record BookingDto(
    int Id,
    int HotelId,
    string HotelName,
    string City,
    string GuestName,
    string GuestEmail,
    string GuestPhone,
    DateTime CheckIn,
    DateTime CheckOut,
    decimal TotalPrice,
    string Status,
    DateTime CreatedAt
);

/// <summary>Payload for changing a booking status.</summary>
public sealed record UpdateBookingStatusRequest(string Status);

/// <summary>Aggregate statistics shown in the administrator dashboard.</summary>
public sealed record AdminStatsDto(
    int TotalHotels,
    int TotalUsers,
    int TotalBookings,
    int PendingBookings,
    decimal TotalRevenue
);
