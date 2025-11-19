using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AttendanceSystem.Models.Enums;

namespace AttendanceSystem.Models
{
    public class Printer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string PrinterName { get; set; } = string.Empty; // Nombre en el sistema operativo

        public int? DeviceId { get; set; }

        [MaxLength(50)]
        public string? IpAddress { get; set; }

        public ConnectionType ConnectionType { get; set; } = ConnectionType.USB;

        public int PaperWidth { get; set; } = 80; // mm

        public bool IsActive { get; set; } = true;

        public DateTime? LastPrint { get; set; }

        // Navigation properties
        [ForeignKey("DeviceId")]
        public virtual Device? Device { get; set; }
    }
}
