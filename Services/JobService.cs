using System;
using System.Collections.Generic;
using System.Linq;
using AccountabilityTracker.Models;

namespace AccountabilityTracker.Services
{
    public interface IJobService
    {
        IEnumerable<JobApplication> GetJobs();
        JobApplication? GetJob(Guid id);
        void AddJob(JobApplication job);
        void UpdateJob(JobApplication job);
        void DeleteJob(Guid id);
    }

    public class JobService : IJobService
    {
        private List<JobApplication> _jobs = new List<JobApplication>
        {
            new JobApplication 
            { 
                Company = "Tech Corp", 
                Position = "Senior Developer", 
                Status = JobStatus.Interviewing, 
                NextStep = "System Design Interview on Friday",
                Notes = "Referral from Sarah."
            },
            new JobApplication 
            { 
                Company = "Startup Inc", 
                Position = "Full Stack Engineer", 
                Status = JobStatus.Applied, 
                NextStep = "Waiting for response"
            },
            new JobApplication
            {
                Company = "Big Data Co",
                Position = "Data Engineer",
                Status = JobStatus.Rejected,
                Notes = "They wanted more Python experience."
            }
        };

        public IEnumerable<JobApplication> GetJobs() => _jobs;

        public JobApplication? GetJob(Guid id) => _jobs.FirstOrDefault(j => j.Id == id);

        public void AddJob(JobApplication job)
        {
            if (job.Id == Guid.Empty) job.Id = Guid.NewGuid();
            _jobs.Add(job);
        }

        public void UpdateJob(JobApplication job)
        {
            var existing = GetJob(job.Id);
            if (existing != null)
            {
                existing.Company = job.Company;
                existing.Position = job.Position;
                existing.Status = job.Status;
                existing.DateApplied = job.DateApplied;
                existing.ContactName = job.ContactName;
                existing.ContactEmail = job.ContactEmail;
                existing.NextStep = job.NextStep;
                existing.Notes = job.Notes;
            }
        }

        public void DeleteJob(Guid id)
        {
            var job = GetJob(id);
            if (job != null) _jobs.Remove(job);
        }
    }
}
