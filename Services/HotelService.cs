using System.Net.Http.Json;
using hotel.Models;

namespace hotel.Services;

public class HotelService(HttpClient http, ApiFeedbackService feedback)
{
    private List<Hotel> _hotels =
    [
        new(1, "Lagos Oriental Hotel", "Lagos", "Victoria Island, Lagos - 3 Lekki Road", 253000, "Save ₦25,000", "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=600", 8.1, 85010, ["Bar", "Pool", "Restaurant", "Internet", "Gym"]),
        new(2, "Eko Hotel & Suites", "Lagos", "Victoria Island, Lagos - Plot 1415 Adetokunbo Ademola", 320000, "Save ₦35,000", "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=600", 8.8, 98500, ["Bar", "Pool", "Restaurant", "Internet", "Gym"]),
        new(3, "The Wheatbaker Lagos", "Lagos", "Ikoyi, Lagos - 4 Onitolo Road", 420000, "Save ₦40,000", "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=600", 9.4, 54200, ["Bar", "Pool", "Restaurant", "Internet", "Gym"]),
        new(4, "Luxol Homes & Suites", "Lagos", "Ikeja, Lagos - 12 Allen Avenue", 95000, "Up to 30% off", "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=600", 7.8, 19200, ["Bar", "Restaurant", "Internet"]),
        new(5, "Delta Continental Hotel", "Lagos", "Ajao Estate, Lagos - 18 Airport Road", 54000, "Save ₦14,950", "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=600", 7.1, 9218, ["Bar", "Gym", "Restaurant", "Pool", "Internet"]),
        new(6, "Excel Oriental Hotel", "Lagos", "Mafoluku, Lagos - 16 Airport Road", 65000, "Save ₦14,950", "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=600", 7.3, 11400, ["Bar", "Restaurant", "Internet"]),
        new(7, "Wavecrest Beach Resort", "Lagos", "Ibeju-Lekki, Lagos - Coastal Road", 38000, "Up to 18% off", "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=600", 6.9, 6400, ["Bar", "Pool"]),
        new(8, "Transcorp Hilton Abuja", "Abuja", "Maitama, Abuja - 1 Aguiyi Ironsi Street", 360000, "Up to 10% off", "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=600", 9.1, 94120, ["Bar", "Pool", "Restaurant", "Internet", "Gym"]),
        new(9, "The Corinthia Villa Hotel", "Abuja", "Garki 2, Abuja - Arochukwu Street", 82000, "Up to 20% off", "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=600", 8.3, 31400, ["Bar", "Pool", "Restaurant", "Internet"]),
        new(10, "Fraser Suites Abuja", "Abuja", "Central Business District, Abuja", 290000, "Save ₦22,000", "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=600", 9.0, 47800, ["Bar", "Pool", "Restaurant", "Internet", "Gym"]),
        new(11, "Abuja Continental Hotel", "Abuja", "Wuse Zone 4, Abuja - Ladi Kwali Way", 175000, "Save ₦15,000", "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=600", 8.4, 39100, ["Bar", "Pool", "Restaurant", "Internet", "Gym"]),
        new(12, "Florence Hotel and Suites", "Benin", "Benin, Edo - 42 Sapele Road", 45000, "Up to 27% off", "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=600", 7.6, 12850, ["Bar", "Restaurant", "Internet"]),
        new(13, "White Stone Hotel and Resort", "Port Harcourt", "Port Harcourt, Rivers - New GRA", 72000, "Up to 15% off", "https://images.unsplash.com/photo-1582719508461-905c673771fd?w=600", 7.9, 15430, ["Bar", "Pool", "Restaurant", "Internet"]),
        new(14, "Presidential Hotel PH", "Port Harcourt", "GRA Phase 2, Port Harcourt", 210000, "Save ₦18,000", "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=600", 8.6, 42900, ["Bar", "Pool", "Restaurant", "Internet", "Gym"]),
        new(15, "Tinapa Lakeside Hotel", "Calabar", "Adiabo, Calabar - Cross River", 68000, "Up to 20% off", "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=600", 8.0, 21500, ["Bar", "Pool", "Restaurant", "Internet"]),
        new(16, "Ibom Icon Hotel & Golf Resort", "Uyo", "Nwaniba Road, Uyo - Akwa Ibom", 185000, "Save ₦20,000", "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=600", 8.7, 36800, ["Bar", "Pool", "Restaurant", "Internet", "Gym"])
    ];

    public async Task LoadHotelsAsync(CancellationToken cancellationToken = default)
    {
        feedback.BeginRequest();
        try
        {
            var hotels = await http.GetFromJsonAsync<List<Hotel>>("api/hotels", cancellationToken);
            if (hotels is { Count: > 0 })
                _hotels = hotels;
        }
        catch (HttpRequestException)
        {
            feedback.ShowError("Could not refresh hotels. Showing the saved catalog.");
        }
        finally
        {
            feedback.EndRequest();
        }
    }

    public async Task<BookingDto?> CreateBookingAsync(
        int hotelId,
        string guestName,
        string guestEmail,
        string guestPhone,
        DateTime checkIn,
        DateTime checkOut,
        CancellationToken cancellationToken = default)
    {
        feedback.BeginRequest();
        try
        {
            var response = await http.PostAsJsonAsync("api/bookings",
                new CreateBookingRequestDto(
                    hotelId,
                    guestName,
                    guestEmail,
                    guestPhone,
                    new DateTimeOffset(checkIn),
                    new DateTimeOffset(checkOut)),
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                feedback.ShowError("We couldn't create your booking.");
                return null;
            }

            var booking = await response.Content.ReadFromJsonAsync<BookingDto>(cancellationToken: cancellationToken);
            if (booking is null)
            {
                feedback.ShowError("The booking response was invalid.");
                return null;
            }

            feedback.ShowSuccess($"Booking #{booking.Id} created successfully.");
            return booking;
        }
        catch (HttpRequestException)
        {
            feedback.ShowError("Could not connect to the booking service.");
            return null;
        }
        finally
        {
            feedback.EndRequest();
        }
    }

    public List<Hotel> SearchHotels(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return _hotels;

        return _hotels
            .Where(h =>
                h.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                h.City.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                h.Area.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Hotel> FilterHotels(string? query, decimal? maxPrice, List<string> amenities, string sortBy)
    {
        IEnumerable<Hotel> results = SearchHotels(query);

        if (maxPrice is > 0)
            results = results.Where(h => h.PricePerNight <= maxPrice.Value);

        if (amenities is { Count: > 0 })
            results = results.Where(h => h.Amenities is not null && amenities.All(a => h.Amenities.Contains(a)));

        return sortBy switch
        {
            "luxury" => results.Where(h => h.PricePerNight >= 200000).OrderByDescending(h => h.PricePerNight).ToList(),
            "cheap" => results.Where(h => h.PricePerNight <= 80000).OrderBy(h => h.PricePerNight).ToList(),
            "best" => results.Where(h => h.ReviewScore >= 8.5).OrderByDescending(h => h.ReviewScore).ToList(),
            "popular" => results.Where(h => h.LikesCount >= 40000).OrderByDescending(h => h.LikesCount).ToList(),
            _ => results.ToList()
        };
    }

    public (List<Hotel> Hotels, List<string> Locations) GetSuggestions(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return ([], []);

        var matchingHotels = _hotels
            .Where(h => h.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        h.City.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Take(5)
            .ToList();

        var matchingLocations = _hotels
            .Where(h => h.Area.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        h.City.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Select(h => h.City)
            .Distinct()
            .Take(5)
            .ToList();

        return (matchingHotels, matchingLocations);
    }

    public Hotel? GetHotelById(int id) =>
    _hotels.FirstOrDefault(h => h.Id == id);

public List<Hotel> GetNearbyHotels(string city, int excludeId) =>
    _hotels
        .Where(h => h.Id != excludeId)
        .OrderByDescending(h => h.City == city)
        .Take(12)
        .ToList();
}
