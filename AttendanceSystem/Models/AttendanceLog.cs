using System.ComponentModel.DataAnnotations;

namespace AttendanceSystem.Models
{
    public class AttendanceLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string ActionType { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public int? EmployeeId { get; set; }

        public int? DeviceId { get; set; }

        [MaxLength(50)]
        public string? IpAddress { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
