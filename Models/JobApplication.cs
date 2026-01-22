using System;

namespace AccountabilityTracker.Models
{
    public class JobApplication
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Company { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public JobStatus Status { get; set; } = JobStatus.Applied;
        public DateTime DateApplied { get; set; } = DateTime.Now;
        public string? ContactName { get; set; }
        public string? ContactEmail { get; set; }
        public string? NextStep { get; set; }
        public string? Notes { get; set; }
    }

    public enum JobStatus
    {
        Applied,
        Interviewing,
        Offer,
        Rejected,
        Ghosted,
        Accepted
    }
}
