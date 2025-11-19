using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.Models
{
    public class TicketTemplate
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? HeaderText { get; set; }

        [MaxLength(200)]
        public string? FooterText { get; set; }

        public bool IncludeLogo { get; set; } = false;

        [MaxLength(500)]
        public string? LogoPath { get; set; }

        public bool IncludePhoto { get; set; } = false;

        public int FontSize { get; set; } = 10;

        public bool IsDefault { get; set; } = false;
    }
}
