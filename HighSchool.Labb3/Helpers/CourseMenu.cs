using HighSchool.Labb3.Data;
using HighSchool.Labb3.Services;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace HighSchool.Labb3.Helpers
{
    internal class CourseMenu
    {
        public static bool Show(HighschoolDB context)
        {
            bool back = false;

            while (!back)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[yellow]Courses Menu[/]")
                        .PageSize(10)
                        .AddChoices(new[]
                        {
                        "Show active courses",
                        "Back"
                        })
                );

                Console.Clear();

                switch (choice)
                {
                    case "Show active courses":
                        CourseService.ActiveCourses(context);
                        break;

                    case "Back":
                        back = true;
                        break;
                }

                if (!back)
                {
                    AnsiConsole.MarkupLine("[grey]Press any key to return to Courses menu...[/]");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            return true;
        }
    }
}
