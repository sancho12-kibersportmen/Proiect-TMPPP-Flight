using FlightBooking.Behavioral.Command;
using FlightBooking.Behavioral.Observer;
using FlightBooking.Data;
using FlightBooking.Factories;
using FlightBooking.Factories.Output;
using FlightBooking.Interfaces;
using FlightBooking.Services;
using FlightBooking.Structural.Adapter;
using FlightBooking.Structural.Proxy;
using FlightBooking.Utils;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ── Folder pentru date persistente ──────────────────────────────────
// Datele se salveaza in: FlightBooking/AppData/
var dataFolder = Path.Combine(AppContext.BaseDirectory, "AppData");

// ── Repositories JSON (persistente) ─────────────────────────────────
// Zborurile si rezervarile se pastreaza intre restartari
builder.Services.AddSingleton<IFlightRepository>(sp =>
{
    var repo = new JsonFlightRepository(dataFolder);
    DataSeeder.Seed(repo); // adauga date demo DOAR daca fisierul e gol
    return repo;
});

builder.Services.AddSingleton<IReservationRepository>(sp =>
    new JsonReservationRepository(dataFolder, sp.GetRequiredService<IFlightRepository>()));

// ── Servicii ─────────────────────────────────────────────────────────
builder.Services.AddSingleton<IPricingStrategy, StandardPricingStrategy>();

builder.Services.AddSingleton<BookingService>(sp => new BookingService(
    sp.GetRequiredService<IReservationRepository>(),
    sp.GetRequiredService<IPricingStrategy>(),
    sp.GetRequiredService<IFlightRepository>()));

builder.Services.AddSingleton<FlightSearchService>();

builder.Services.AddSingleton<CachedFlightSearchProxy>(sp =>
    new CachedFlightSearchProxy(sp.GetRequiredService<FlightSearchService>()));

// ── Adapter plata ────────────────────────────────────────────────────
builder.Services.AddSingleton<IPaymentProcessor>(_ => new StripeAdapter(new StripeGateway()));
builder.Services.AddSingleton<PaymentService>();

// ── Factory Method / Abstract Factory ────────────────────────────────
builder.Services.AddSingleton<TicketOutputService>(_ => new TicketOutputService(new ConsoleOutputFactory()));
builder.Services.AddSingleton<NotificationFactory>(_ => new EmailNotificationFactory());

// ── Behavioral ───────────────────────────────────────────────────────
builder.Services.AddSingleton<BookingCommandInvoker>();
builder.Services.AddSingleton<FlightBooking.Behavioral.Observer.FlightMonitor>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Error");

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<FlightBooking.Components.App>()
   .AddInteractiveServerRenderMode();

app.Run();
