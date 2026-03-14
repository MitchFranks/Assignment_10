// This file defines the API controller for bowlers.
// A controller is a class that handles incoming HTTP requests and returns responses.
// In this case, when someone sends a GET request to /api/bowlers,
// this controller queries the database and returns bowler data as JSON.
//
// Key concepts:
//   - [ApiController]: Tells ASP.NET this is a Web API controller (not an MVC view controller)
//   - [Route]: Defines the URL pattern for this controller's endpoints
//   - Dependency Injection: The controller receives the database context through its constructor

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BowlingAPI.Data;

namespace BowlingAPI.Controllers
{
    // [Route("api/[controller]")] means the URL will be /api/bowlers
    // The [controller] placeholder is replaced with the class name minus "Controller"
    // So "BowlersController" becomes "bowlers" → /api/bowlers
    [Route("api/[controller]")]
    [ApiController]
    public class BowlersController : ControllerBase
    {
        // _context is our database connection. We store it as a private field
        // so all methods in this controller can use it.
        private readonly BowlingLeagueContext _context;

        // Constructor: ASP.NET's dependency injection system automatically
        // passes in the BowlingLeagueContext when this controller is created.
        // This is called "constructor injection" — one of the most common
        // patterns in ASP.NET.
        public BowlersController(BowlingLeagueContext context)
        {
            _context = context;
        }

        // GET: api/bowlers
        // This method handles HTTP GET requests to /api/bowlers.
        // It returns a list of bowlers who are on the Marlins or Sharks teams.
        [HttpGet]
        public async Task<IActionResult> GetBowlers()
        {
            // LINQ query explanation:
            // 1. _context.Bowlers — starts with all bowlers in the database
            // 2. .Include(b => b.Team) — "eager loads" the related Team data
            //    so we can access the TeamName (without this, Team would be null)
            // 3. .Where(...) — filters to only Marlins (TeamID=1) and Sharks (TeamID=2)
            // 4. .Select(...) — transforms each bowler into an anonymous object
            //    with only the fields we need (this is called "projection")
            // 5. .ToListAsync() — executes the query asynchronously and returns a list
            var bowlers = await _context.Bowlers
                .Include(b => b.Team)
                .Where(b => b.Team!.TeamName == "Marlins" || b.Team!.TeamName == "Sharks")
                .Select(b => new
                {
                    b.BowlerID,
                    b.BowlerFirstName,
                    b.BowlerMiddleInit,
                    b.BowlerLastName,
                    TeamName = b.Team!.TeamName,
                    b.BowlerAddress,
                    b.BowlerCity,
                    b.BowlerState,
                    b.BowlerZip,
                    b.BowlerPhoneNumber
                })
                .ToListAsync();

            // Ok() wraps the data in a 200 OK HTTP response with JSON body.
            // ASP.NET automatically serializes the C# objects into JSON.
            return Ok(bowlers);
        }
    }
}
