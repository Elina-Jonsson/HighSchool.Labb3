using HighSchool.Labb3.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Spectre.Console;
using HighSchool.Labb3.Services;

namespace HighSchool.Labb3.Helpers
{
    internal class MenuHelper
    {
        public static void ShowMenu(HighschoolDB context)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                AnsiConsole.MarkupLine("[magenta]=== HighSchool Management System ===[/]\n");

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("Please choose an option..")
                        .PageSize(10)
                        .AddChoices(new[]
                        {
                       "Students",
                       "Staff",
                       "Courses",
                       "Grades",
                        "Exit"
                        })
                );

                Console.Clear();

                switch (choice)
                {
                    case "Students":
                        StudentMenu.Show(context);
                        break;
                    case "Staff":
                        StaffMenu.Show(context);
                        break;
                    case "Courses":
                        CourseMenu.Show(context);
                        break;
                    case "Grades":
                        GradeMenu.Show(context);
                        break;
                    case "Exit":
                        running = false;
                        break;
                }
            }
        }
    }
}
