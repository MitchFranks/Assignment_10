// This file defines the Bowler model class.
// A "model" is a C# class that represents a row in a database table.
// Each property maps to a column in the "Bowlers" table of the SQLite database.
// Entity Framework Core (EF Core) uses this class to read data from the database
// and convert it into C# objects we can work with.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BowlingAPI.Models
{
    // The [Table] attribute tells EF Core which database table this class maps to.
    // Without it, EF Core would look for a table named "Bowler" (the class name),
    // but our actual table is called "Bowlers".
    [Table("Bowlers")]
    public class Bowler
    {
        // [Key] marks this property as the primary key for the table.
        // EF Core uses it to uniquely identify each bowler.
        [Key]
        public int BowlerID { get; set; }

        public string? BowlerLastName { get; set; }

        public string? BowlerFirstName { get; set; }

        // Middle initial can be null (some bowlers don't have one)
        public string? BowlerMiddleInit { get; set; }

        public string? BowlerAddress { get; set; }

        public string? BowlerCity { get; set; }

        public string? BowlerState { get; set; }

        public string? BowlerZip { get; set; }

        public string? BowlerPhoneNumber { get; set; }

        // TeamID is a foreign key that links each bowler to a team.
        // This is how we know which team a bowler belongs to.
        public int TeamID { get; set; }

        // This is a "navigation property" — it lets EF Core automatically
        // load the related Team object when we query for bowlers.
        // The [ForeignKey] attribute tells EF Core that TeamID is the
        // foreign key column that connects Bowler to Team.
        [ForeignKey("TeamID")]
        public Team? Team { get; set; }
    }
}
