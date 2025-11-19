using AttendanceSystem.Models.Enums;

namespace AttendanceSystem.Models.DTOs
{
    public class AttendanceEventArgs : EventArgs
    {
        public string UserId { get; set; } = string.Empty;
        public DateTime CheckTime { get; set; }
        public VerifyMode VerifyMode { get; set; }
        public CheckType CheckType { get; set; }
        public int WorkCode { get; set; }
        public int DeviceId { get; set; }
    }
}
