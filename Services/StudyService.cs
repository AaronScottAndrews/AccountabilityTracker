using System;
using System.Collections.Generic;
using System.Linq;
using AccountabilityTracker.Models;

namespace AccountabilityTracker.Services
{
    public interface IStudyService
    {
        IEnumerable<StudyCourse> GetCourses();
        StudyCourse? GetCourse(Guid id);
        void AddCourse(StudyCourse course);
        void UpdateCourse(StudyCourse course);
        void DeleteCourse(Guid id);
    }

    public class StudyService : IStudyService
    {
        private List<StudyCourse> _courses = new List<StudyCourse>
        {
            new StudyCourse
            {
                CourseName = "Advanced Blazor",
                Provider = "Pluralsight",
                TotalModules = 12,
                CompletedModules = 4,
                Status = CourseStatus.InProgress,
                Notes = "Need to finish security module."
            },
            new StudyCourse
            {
                CourseName = "System Design Interview Prep",
                Provider = "YouTube",
                TotalModules = 50,
                CompletedModules = 10,
                Status = CourseStatus.InProgress
            },
            new StudyCourse
            {
                CourseName = "Intro to Kubernetes",
                Provider = "Udemy",
                TotalModules = 20,
                CompletedModules = 0,
                Status = CourseStatus.NotStarted
            }
        };

        public IEnumerable<StudyCourse> GetCourses() => _courses;

        public StudyCourse? GetCourse(Guid id) => _courses.FirstOrDefault(c => c.Id == id);

        public void AddCourse(StudyCourse course)
        {
            if (course.Id == Guid.Empty) course.Id = Guid.NewGuid();
            _courses.Add(course);
        }

        public void UpdateCourse(StudyCourse course)
        {
            var existing = GetCourse(course.Id);
            if (existing != null)
            {
                existing.CourseName = course.CourseName;
                existing.Provider = course.Provider;
                existing.TotalModules = course.TotalModules;
                existing.CompletedModules = course.CompletedModules;
                existing.Status = course.Status;
                existing.Notes = course.Notes;
            }
        }

        public void DeleteCourse(Guid id)
        {
            var course = GetCourse(id);
            if (course != null) _courses.Remove(course);
        }
    }
}
