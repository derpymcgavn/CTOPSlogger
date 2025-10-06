using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CTOPSlogger.Data
{
    public enum UserRole { Admin, Crematory, Transport, Viewer }
    public enum TicketStatus { New, InProgress, Completed, Printed }
    public enum OpsLogStatus { Open, Closed }

    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required, MaxLength(128)] public string DisplayName { get; set; } = string.Empty;
        [Required, MaxLength(256)] public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
    }

    public class Ticket
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int TicketNumber { get; set; }
        public Guid CreatedByUserId { get; set; }
        public Guid? ClaimedByUserId { get; set; }
        [Required, MaxLength(256)] public string DecedentName { get; set; } = string.Empty;
        [MaxLength(64)] public string CaseNumber { get; set; } = string.Empty;
        public TicketStatus Status { get; set; } = TicketStatus.New;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ClaimedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? PrintedAt { get; set; }
        public string Notes { get; set; }
        [Timestamp] public byte[] RowVersion { get; set; }
    }

    public class OpsLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CreatedByUserId { get; set; }
        public Guid? RelatedTicketId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [MaxLength(32)] public string Unit { get; set; } = string.Empty; // Retort / unit id
        [MaxLength(32)] public string Shift { get; set; } = string.Empty; // Day / Night
        public string Body { get; set; } = string.Empty; // Free text
        public OpsLogStatus Status { get; set; } = OpsLogStatus.Open;
        public DateTime? ClosedAt { get; set; }
        [Timestamp] public byte[] RowVersion { get; set; }
    }

    public class TicketEvent
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid TicketId { get; set; }
        [Required, MaxLength(32)] public string EventType { get; set; } = string.Empty; // Created, Claimed, Updated, Completed, Printed, Reopened
        [MaxLength(512)] public string Description { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
