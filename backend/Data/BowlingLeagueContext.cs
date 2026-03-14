// This file defines the DbContext — the main class that EF Core uses to
// interact with the database. Think of it as the "bridge" between your
// C# code and the SQLite database.
//
// A DbContext does three things:
//   1. Manages the database connection
//   2. Maps your C# model classes to database tables (via DbSet properties)
//   3. Lets you query and save data using LINQ instead of raw SQL

using Microsoft.EntityFrameworkCore;
using BowlingAPI.Models;

namespace BowlingAPI.Data
{
    public class BowlingLeagueContext : DbContext
    {
        // The constructor accepts DbContextOptions, which contains the
        // connection string and other configuration. This gets passed in
        // from Program.cs when we register the context with dependency injection.
        public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options)
            : base(options)
        {
        }

        // DbSet<Bowler> tells EF Core: "There is a table in the database
        // that holds Bowler objects." You can think of a DbSet as a
        // collection that represents an entire database table.
        // When you write _context.Bowlers, you're querying the Bowlers table.
        public DbSet<Bowler> Bowlers { get; set; }

        // Same thing for Teams — this maps to the Teams table.
        public DbSet<Team> Teams { get; set; }
    }
}
