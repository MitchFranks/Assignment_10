// Program.cs is the entry point for the ASP.NET Web API application.
// This is where we configure all the services (like database access, CORS, controllers)
// and set up the HTTP request pipeline (middleware).
//
// Think of this file as the "recipe" that tells ASP.NET how to build and run your app.

using Microsoft.EntityFrameworkCore;
using BowlingAPI.Data;

// ========== 1. CREATE THE BUILDER ==========
// The builder is used to configure services before the app starts.
// Services are reusable components (like database connections) that get
// "injected" into controllers and other classes when needed.
var builder = WebApplication.CreateBuilder(args);

// ========== 2. REGISTER SERVICES ==========

// Add controller support — this tells ASP.NET to look for [ApiController] classes
// and map their routes automatically. Without this, our BowlersController wouldn't work.
builder.Services.AddControllers();

// Register the database context with dependency injection.
// This tells ASP.NET: "When someone asks for a BowlingLeagueContext,
// create one connected to our SQLite database."
// The connection string points to BowlingLeague.sqlite in the project folder.
builder.Services.AddDbContext<BowlingLeagueContext>(options =>
    options.UseSqlite("Data Source=BowlingLeague.sqlite"));

// Add CORS (Cross-Origin Resource Sharing) policy.
// By default, browsers block requests from one domain to another for security.
// Since our React frontend (localhost:3000) and API (localhost:5196) run on
// different ports, the browser considers them different "origins."
// This CORS policy tells the API: "Allow requests from our React frontend."
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        // Allow any localhost port so the React dev server can connect
        // regardless of which port Vite assigns
        policy.SetIsOriginAllowed(origin =>
                new Uri(origin).Host == "localhost")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ========== 3. BUILD THE APP ==========
var app = builder.Build();

// ========== 4. CONFIGURE THE MIDDLEWARE PIPELINE ==========
// Middleware runs in order for every HTTP request. The order matters!

// Enable CORS using the policy we defined above
app.UseCors("AllowReactApp");

// Map controller routes — this tells ASP.NET to use the [Route] attributes
// on our controllers to determine which URL maps to which method.
app.MapControllers();

// ========== 5. START THE APP ==========
// This starts listening for HTTP requests on the configured port (5196)
app.Run();
