using HighSchool.Labb3.Data;
using HighSchool.Labb3.Models;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HighSchool.Labb3.Services
{
    internal class StudentService
    {
        public static bool AddStudent(HighschoolDB context)
        {
            // Format the first and last name to have the first letter capitalized
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;

            Console.WriteLine("Please write the following information to add a new student.");
            Console.Write("Firstname: ");
            string firstName = Console.ReadLine();
            string formattedFirstName = textInfo.ToTitleCase(firstName.ToLower());

            Console.Write("Lastname: ");
            string lastName = Console.ReadLine();
            string formattedLastName = textInfo.ToTitleCase(lastName.ToLower());

            Console.Write("Social security number: ");
            string socialNumber = Console.ReadLine();

            // Display available classes from the database
            Console.WriteLine("\nAvalible classes:");
            var classes = context.Classes.ToList();
            foreach (var c in classes)
            {
                Console.WriteLine($"{c.ClassId} - {c.ClassName}");
            }

            Console.WriteLine("Please choose a class by number to add the student");
            int.TryParse(Console.ReadLine(), out int classId);

            // Find the class in the database with the selected ID
            var selectedClass = context.Classes.FirstOrDefault(c => c.ClassId == classId);
            if (selectedClass == null)
            {
                Console.WriteLine("Could not find the class, student will not be added.");
                Console.ReadKey();
                return false;
            }

            // Link the student to the chosen class by setting ClassId
            // selectedClass is the class chosen by the user
            // ClassId is the unique ID in the database
            var newStudent = new Student();
            newStudent.FirstName = formattedFirstName;
            newStudent.LastName = formattedLastName;
            newStudent.SocialNumber = socialNumber;
            newStudent.ClassId = selectedClass.ClassId;

            context.Students.Add(newStudent);
            context.SaveChanges();

            Console.WriteLine($"Student {firstName} {lastName} {socialNumber} has been added in class {selectedClass.ClassName}");
            Console.WriteLine($"Student ID: {newStudent.StudentId}");
            return true;
        }

        public static bool PrintStudentClass(HighschoolDB context)
        {

            Console.WriteLine("All classes:");

            // Fetch all classes from the database and store them in a list
            var classes = context.Classes.ToList();

            foreach (var c in classes)
            {
                Console.WriteLine($"{c.ClassId} - {c.ClassName}");
            }

            Console.WriteLine();
            Console.WriteLine("Please choose a class by number:");

            int.TryParse(Console.ReadLine(), out int selectedClassId);

            // Fetch the class from the database that matches the selected ClassId
            // Include is used to load related Students for that class
            var selectedClass = context.Classes
                  .Include(c => c.Students)
                  .FirstOrDefault(c => c.ClassId == selectedClassId);

            if (selectedClass == null)
            {
                Console.WriteLine("Could not find the class.");
                return false;
            }

            Console.WriteLine($"\nStudents in class {selectedClass.ClassName}:");

            foreach (var student in selectedClass.Students)
            {
                Console.WriteLine($"{student.FirstName} {student.LastName}");
            }

            return true;
        }

        public static void PrintStudents(HighschoolDB context)
        {
            var sortChoiceString = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[yellow]Sort students by:[/]")
                .AddChoices(new[] { "Firstname", "Lastname" })
            );

            var orderChoiceString = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Sort order:[/]")
                    .AddChoices(new[] { "Ascending", "Descending" })
            );

            // Start building the query
            IQueryable<Student> query = context.Students;

            if (sortChoiceString == "Firstname")
            {
                if (orderChoiceString == "Ascending")
                    query = query.OrderBy(s => s.FirstName);
                else
                    query = query.OrderByDescending(s => s.FirstName);
            }
            else
            {
                if (orderChoiceString == "Ascending")
                    query = query.OrderBy(s => s.LastName);
                else
                    query = query.OrderByDescending(s => s.LastName);
            }

            // Get results
            var students = query.ToList();

            foreach (var s in students)
            {
                Console.WriteLine($"{s.FirstName} {s.LastName}");
            }
        }

        public static void StudentCourseGrade(HighschoolDB context)
        {

            // Get all students with their classes and courses
            var students = context.Students
                .Include(s => s.Class)          
                .Include(s => s.StudentCourses) 
                .ToList();

            foreach (var s in students)
            {
                Console.WriteLine($"Student: {s.FirstName} {s.LastName}");
                Console.WriteLine($"Class: {s.Class.ClassName}");

                if (s.StudentCourses.Any())
                {
                    Console.WriteLine("Courses and Grades:");
                    foreach (var sc in s.StudentCourses)
                    {
                        // Get course and teacher details separately
                        var course = context.Courses.FirstOrDefault(c => c.CourseId == sc.CourseId);
                        var teacher = context.Employees.FirstOrDefault(e => e.EmployeeId == sc.GradedBy);

                        string courseName;
                        if (course != null)
                        {
                            courseName = course.CourseName;
                        }
                        else
                        {
                            courseName = "Could not find the course name.";
                        }

                        string teacherName;
                        if (teacher != null)
                        {
                            teacherName = teacher.Name;
                        }
                        else
                        {
                            teacherName = "Could not find the teachers name.";
                        }

                        Console.WriteLine($"  - {courseName}: {sc.Grade} (graded by {teacherName} on {sc.DateOfGrade})");
                    }
                }
                else
                {
                    Console.WriteLine("No courses enrolled.");
                }
                Console.WriteLine();
            }
        }
    }
}
