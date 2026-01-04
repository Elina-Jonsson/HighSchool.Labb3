using HighSchool.Labb3.Data;
using HighSchool.Labb3.Models;
using HighSchool.Labb3.Services;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HighSchool.Labb3.Helpers
{
    internal class StaffMenu
    {
        public static bool Show(HighschoolDB context)
        {
            bool back = false;

            while (!back)
            {
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[yellow]Staff Menu[/]")
                        .PageSize(10)
                        .AddChoices(new[]
                        {
                        "Show all staff",
                        "Show staff by department",
                        "Add staff",
                        "Back"
                        })
                );

                Console.Clear();

                switch (choice)
                {
                    case "Show all staff":
                        StaffService.PrintStaff(context);
                        break;

                    case "Show staff by department":
                        StaffService.ShowDepartment(context);
                        break;

                    case "Add staff":
                        StaffService.AddStaff(context);
                        break;

                    case "Back":
                        back = true;
                        break;
                }

                if (!back)
                {
                    AnsiConsole.MarkupLine("[grey]Press any key to return to Staff menu...[/]");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            return true;
        }
    }
}
