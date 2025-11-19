using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.Models
{
    public class Device
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? SerialNumber { get; set; }

        [Required]
        [MaxLength(50)]
        public string IpAddress { get; set; } = string.Empty;

        public int Port { get; set; } = 4370;

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(50)]
        public string? DeviceModel { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime? LastSync { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
        public virtual ICollection<Printer> Printers { get; set; } = new List<Printer>();
    }
}
