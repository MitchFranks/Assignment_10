// This file defines the Team model class.
// It represents a row in the "Teams" table of the SQLite database.
// Each bowling team has an ID, a name, and a captain.

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BowlingAPI.Models
{
    // Map this class to the "Teams" table in the database
    [Table("Teams")]
    public class Team
    {
        // Primary key for the Teams table
        [Key]
        public int TeamID { get; set; }

        public string? TeamName { get; set; }

        // CaptainID references which bowler is the team captain.
        // We don't need a navigation property here since the assignment
        // only asks us to display the team name.
        public int CaptainID { get; set; }
    }
}
