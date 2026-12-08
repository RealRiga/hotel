using HotelApi.Models;
using HotelApi.Services;
using Microsoft.EntityFrameworkCore;

namespace HotelApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<HotelEntity> Hotels => Set<HotelEntity>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
    }

    public static void Seed(AppDbContext db, IConfiguration configuration, bool isDevelopment)
    {
        db.Database.EnsureCreated();

        if (!db.Users.Any(u => u.Role == "Admin"))
        {
            var adminEmail = configuration["SeedAdmin:Email"];
            var adminPassword = configuration["SeedAdmin:Password"];
            if (isDevelopment)
            {
                adminEmail ??= "admin@hotels.ng";
                adminPassword ??= "Admin123!";
            }

            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
                throw new InvalidOperationException(
                    "SeedAdmin:Email and SeedAdmin:Password are required to create the initial administrator.");

            db.Users.Add(new User
            {
                Name = configuration["SeedAdmin:Name"] ?? "Hotels.ng Admin",
                Email = adminEmail.Trim().ToLowerInvariant(),
                PasswordHash = JwtService.HashPassword(adminPassword),
                Role = "Admin"
            });
            db.SaveChanges();
        }

        if (!db.Hotels.Any())
        {
            db.Hotels.AddRange(
                new HotelEntity { Name = "Eko Hotel & Suites", City = "Lagos", Area = "Victoria Island, Lagos", PricePerNight = 340000, Rating = "4.8", ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=600", ReviewScore = 8.9, LikesCount = 98500, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Transcorp Hilton Abuja", City = "Abuja", Area = "Maitama, Abuja", PricePerNight = 285000, Rating = "4.9", ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=600", ReviewScore = 9.1, LikesCount = 74200, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Lagos Continental Hotel", City = "Lagos", Area = "Victoria Island, Lagos", PricePerNight = 220000, Rating = "4.7", ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=600", ReviewScore = 8.6, LikesCount = 62100, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Radisson Blu Anchorage", City = "Lagos", Area = "Victoria Island, Lagos", PricePerNight = 210000, Rating = "4.6", ImageUrl = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=600", ReviewScore = 8.5, LikesCount = 54300, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Ibis Lagos Ikeja", City = "Lagos", Area = "Ikeja, Lagos", PricePerNight = 95000, Rating = "4.3", ImageUrl = "https://images.unsplash.com/photo-1611892440504-42a792e24d32?w=600", ReviewScore = 7.9, LikesCount = 41200, AmenitiesCsv = "Bar,Pool,Restaurant,Internet" },
                new HotelEntity { Name = "Presidential Hotel", City = "Port Harcourt", Area = "GRA, Port Harcourt", PricePerNight = 145000, Rating = "4.5", ImageUrl = "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=600", ReviewScore = 8.2, LikesCount = 38900, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Ibom Icon Hotel & Golf Resort", City = "Uyo", Area = "Nwaniba, Uyo", PricePerNight = 120000, Rating = "4.6", ImageUrl = "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=600", ReviewScore = 8.4, LikesCount = 33400, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Transcorp Hotels Calabar", City = "Calabar", Area = "Murtala Mohammed Hwy, Calabar", PricePerNight = 88000, Rating = "4.3", ImageUrl = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=600", ReviewScore = 7.8, LikesCount = 29100, AmenitiesCsv = "Bar,Pool,Restaurant,Internet" },
                new HotelEntity { Name = "Lagos Oriental Hotel", City = "Lagos", Area = "Victoria Island, Lagos", PricePerNight = 253000, Rating = "4.5", ImageUrl = "https://images.unsplash.com/photo-1596436889106-be35e843f974?w=600", ReviewScore = 8.1, LikesCount = 45000, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Nordic Hotel Lagos", City = "Lagos", Area = "Victoria Island, Lagos", PricePerNight = 180000, Rating = "4.7", ImageUrl = "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=600", ReviewScore = 8.8, LikesCount = 31000, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Fraser Suites Abuja", City = "Abuja", Area = "Central Business District, Abuja", PricePerNight = 260000, Rating = "4.8", ImageUrl = "https://images.unsplash.com/photo-1578683010236-d716f9a3f461?w=600", ReviewScore = 9.0, LikesCount = 52000, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Florence Hotel and Suites", City = "Benin", Area = "GRA, Benin", PricePerNight = 45000, Rating = "4.1", ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=600", ReviewScore = 7.6, LikesCount = 18500, AmenitiesCsv = "Bar,Restaurant,Internet" },
                new HotelEntity { Name = "The Corinthia Villa Hotel", City = "Abuja", Area = "Garki 2, Abuja", PricePerNight = 82000, Rating = "4.2", ImageUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=600", ReviewScore = 8.0, LikesCount = 24600, AmenitiesCsv = "Bar,Pool,Restaurant,Internet" },
                new HotelEntity { Name = "Swiss Spirit Hotel & Suites", City = "Port Harcourt", Area = "New GRA, Port Harcourt", PricePerNight = 75000, Rating = "4.2", ImageUrl = "https://images.unsplash.com/photo-1571896349842-33c89424de2d?w=600", ReviewScore = 7.9, LikesCount = 19800, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Legend Hotel Lagos Airport", City = "Lagos", Area = "Ikeja, Lagos", PricePerNight = 195000, Rating = "4.7", ImageUrl = "https://images.unsplash.com/photo-1542314831-068cd1dbfeeb?w=600", ReviewScore = 8.7, LikesCount = 48900, AmenitiesCsv = "Bar,Pool,Restaurant,Internet,Gym" },
                new HotelEntity { Name = "Grand Pela Hotel & Suites", City = "Abuja", Area = "Durumi, Abuja", PricePerNight = 68000, Rating = "4.1", ImageUrl = "https://images.unsplash.com/photo-1611892440504-42a792e24d32?w=600", ReviewScore = 7.7, LikesCount = 15200, AmenitiesCsv = "Bar,Restaurant,Internet,Gym" }
            );
            db.SaveChanges();
        }
    }
}
