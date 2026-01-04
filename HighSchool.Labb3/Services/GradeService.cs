using HighSchool.Labb3.Data;
using HighSchool.Labb3.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HighSchool.Labb3.Services
{
    internal class GradeService
    {
        public static void SetStudentGrade(HighschoolDB context)
        {
            Console.Clear();

            // Show all students
            var students = context.Students.ToList();
            Console.WriteLine("Students:");
            foreach (var s in students)
            {
                Console.WriteLine($"{s.StudentId}. {s.FirstName} {s.LastName}");
            }

            Console.Write("\nChoose Student ID: ");
            if (!int.TryParse(Console.ReadLine(), out int studentId))
            {
                Console.WriteLine("Invalid Student ID.");
                return;
            }

            // Show all courses
            var courses = context.Courses.ToList();
            Console.WriteLine("\nCourses:");
            foreach (var c in courses)
            {
                Console.WriteLine($"{c.CourseId}. {c.CourseName}");
            }

            Console.Write("\nChoose Course ID: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId))
            {
                Console.WriteLine("Invalid Course ID.");
                return;
            }

            // Show all teachers
            var teachers = context.Employees
                .Where(e => e.Title == "Teacher")
                .ToList();

            Console.WriteLine("\nTeachers:");
            foreach (var t in teachers)
            {
                Console.WriteLine($"{t.EmployeeId}. {t.Name}");
            }

            Console.Write("\nChoose Teacher EmployeeID: ");
            if (!int.TryParse(Console.ReadLine(), out int teacherId))
            {
                Console.WriteLine("Invalid Teacher ID.");
                return;
            }

            Console.Write("\nEnter grade (1–5): ");
            if (!int.TryParse(Console.ReadLine(), out int grade))
            {
                Console.WriteLine("Invalid grade.");
                return;
            }

            using var transaction = context.Database.BeginTransaction();

            try
            {
                // Validate entities
                var student = context.Students.FirstOrDefault(s => s.StudentId == studentId);
                var course = context.Courses.FirstOrDefault(c => c.CourseId == courseId);
                var teacher = context.Employees.FirstOrDefault(e => e.EmployeeId == teacherId);

                if (student == null || course == null || teacher == null)
                {
                    Console.WriteLine("Student, course or teacher not found.");
                    return;
                }

                // Create the grade
                var studentCourse = new StudentCourse
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    Grade = grade,
                    GradedBy = teacherId
                    // DateOfGrade is set by database default
                };

                // Save the changes made in the context to the database
                context.StudentCourses.Add(studentCourse);
                context.SaveChanges();

                // Commit the transaction to make all changes permanent in the database
                transaction.Commit();
                Console.WriteLine("\nGrade successfully saved!");
            }
            catch (Exception ex)
            {
                // Roll back the transaction to undo any changes if an error occurs
                transaction.Rollback();
                Console.WriteLine("\nSomething went wrong. Transaction rolled back.");

                // Print the exception message for debugging purposes
                Console.WriteLine(ex.Message);
            }
        }
    }
}
