namespace hotel.Models;

public record CityDestination(string Name, int HotelCount, string ImageUrl);

public record HotelDeal(
    string Name,
    string Location,
    decimal PricePerNight,
    string Rating,
    string ImageUrl
);

public record FeaturedPlatform(string Name, string Url, string LogoUrl);