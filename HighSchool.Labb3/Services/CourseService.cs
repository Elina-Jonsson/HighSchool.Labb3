using HighSchool.Labb3.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HighSchool.Labb3.Services
{
    internal class CourseService
    {
        public static void ActiveCourses(HighschoolDB context)
        {
            // Get all active courses
            var activeCourses = context.Courses
                .Where(c => c.IsActive)
                .ToList();

            if (activeCourses.Any())
            {
                Console.WriteLine("Active Courses:");
                foreach (var course in activeCourses)
                {
                    Console.WriteLine($"- {course.CourseName}");
                }
            }
            else
            {
                Console.WriteLine("No active courses found.");
            }
        }
    }
}
