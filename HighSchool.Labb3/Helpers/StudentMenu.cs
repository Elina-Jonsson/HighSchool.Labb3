using HighSchool.Labb3.Data;
using HighSchool.Labb3.Models;
using HighSchool.Labb3.Services;
using Microsoft.EntityFrameworkCore;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HighSchool.Labb3.Helpers
{
    internal class StudentMenu
    {
        public static bool Show(HighschoolDB context)
        {
            bool back = false;

            while (!back)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[yellow]Students Menu[/]")
                        .PageSize(10)
                        .AddChoices(new[]
                        {
                        "Show all students",
                        "Show students in class",
                        "Show student grades & courses",
                        "Add student",
                        "Back"
                        })
                );

                Console.Clear();

                switch (choice)
                {
                    case "Show all students":
                        StudentService.PrintStudents(context);
                        break;
                    case "Show students in class":
                        StudentService.PrintStudentClass(context);
                        break;
                    case "Show student grades & courses":
                        StudentService.StudentCourseGrade(context);
                        break;
                    case "Add student":
                        StudentService.AddStudent(context);
                        break;
                    case "Back":
                        back = true;
                        break;
                }

                if (!back)
                {
                    AnsiConsole.MarkupLine("[grey]Press any key to return to Students menu...[/]");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            return true;
        }
    }
}
