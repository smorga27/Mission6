using System.ComponentModel.DataAnnotations;

namespace Mission6.Models
{
    public class Movie
    {
        public int MovieId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Range(1888, 2100)]
        [Required]
        public int Year { get; set; }

        [Required]
        public string Director { get; set; } = string.Empty;

        [Required]
        [RegularExpression("G|PG|PG-13|R", ErrorMessage = "Rating must be G, PG, PG-13, or R.")]
        public string Rating { get; set; } = "PG";

        public bool Edited { get; set; }
        public string? LentTo { get; set; }

        [StringLength(25, ErrorMessage = "Notes must be 25 characters or fewer.")]
        public string? Notes { get; set; }
    }
}