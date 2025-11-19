using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AttendanceSystem.Models.Enums;

namespace AttendanceSystem.Models
{
    public class AttendanceRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        public int? DeviceId { get; set; }

        [Required]
        public DateTime CheckTime { get; set; }

        public CheckType CheckType { get; set; } = CheckType.In;

        public VerifyMode VerifyMode { get; set; } = VerifyMode.Fingerprint;

        public int? WorkCode { get; set; }

        public AttendanceStatus Status { get; set; } = AttendanceStatus.OnTime;

        public decimal? Temperature { get; set; }

        public bool TicketPrinted { get; set; } = false;

        public DateTime? TicketPrintTime { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; } = null!;

        [ForeignKey("DeviceId")]
        public virtual Device? Device { get; set; }
    }
}
