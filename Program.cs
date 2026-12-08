using hotel.Components;
using hotel.Services;

var builder = WebApplication.CreateBuilder(args);

// This for live and interactivity
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton<HotelService>();
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

app.UseAntiforgery();
app.MapStaticAssets(); //works for wwwroot/ (css, images) & isolated .rasor.css files

// App.razor as the root component
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
