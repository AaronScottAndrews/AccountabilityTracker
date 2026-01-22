using System;

namespace AccountabilityTracker.Models
{
    public class StudyCourse
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string CourseName { get; set; } = string.Empty;
        public string Provider { get; set; } = string.Empty;
        public int TotalModules { get; set; }
        public int CompletedModules { get; set; }
        public CourseStatus Status { get; set; } = CourseStatus.NotStarted;
        public string? Notes { get; set; }

        public double ProgressPercentage => TotalModules == 0 ? 0 : (double)CompletedModules / TotalModules * 100;
    }

    public enum CourseStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Paused
    }
}
