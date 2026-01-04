using HighSchool.Labb3.Data;
using HighSchool.Labb3.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
namespace HighSchool.Labb3.Services
{
    internal class StaffService
    {
        public static bool AddStaff(HighschoolDB context)
        {
            Console.WriteLine("Please write the following information to add a new employee:");
            Console.Write("First and lastname: ");
            string? empName = Console.ReadLine();

            // Format the name so it starts with capital letters (Title Case)
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            string formattedName = textInfo.ToTitleCase(empName.ToLower());

            Console.WriteLine();

            // Get a list of distinct titles from the database
            Console.WriteLine("Please choose a work title by number. Avalible titles:");
            var titles = context.Employees
                .Select(e => e.Title)
                .Distinct()
                .ToList();

            // Check if the list of titles is empty
            // If no titles exist in the database, inform the user and exit the method
            if (!titles.Any())
            {
                Console.WriteLine("No titles found.");
                return false;
            }

            // Loop through all titles and display them with a number
            // The user can select a title by entering its number
            for (int i = 0; i < titles.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {titles[i]}");
            }

            int.TryParse(Console.ReadLine(), out int titleChoice);

            // Validate that the user's choice is within the valid range
            // If the number is less than 1 or greater than the number of titles -> invalid
            if (titleChoice < 1 || titleChoice > titles.Count)
            {
                Console.WriteLine("Invalid choice.");
                return false;
            }

            // Show all departments for the user to choose from
            var departments = context.Department.ToList();
            Console.WriteLine("Select a department:");
            for (int i = 0; i < departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {departments[i].Name}");
            }

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > departments.Count)
            {
                Console.WriteLine("Invalid choice.");
                return false;
            }

            var selectedDepartment = departments[choice - 1];

            Console.Write("Monthly salary: ");
            decimal monthlySalary = decimal.Parse(Console.ReadLine()!);

            Console.Write("Hire date (yyyy-mm-dd): ");
            DateTime hireDate = DateTime.Parse(Console.ReadLine()!);

            // Get the selected title from the list
            // Lists are zero-indexed, so subtract 1 from the user's choice
            string empTitle = titles[titleChoice - 1];

            var newEmp = new Employee();
            newEmp.Name = formattedName;
            newEmp.Title = empTitle;
            newEmp.MonthlySalary = monthlySalary;
            newEmp.HireDate = hireDate;
            newEmp.DepartmentID = selectedDepartment.DepartmentID;

            context.Employees.Add(newEmp);
            context.SaveChanges();
            Console.Clear();

            Console.WriteLine($"Employee {empName} with title {empTitle} has been added to department: {newEmp.DepartmentID}.");
            Console.WriteLine($"Employee ID: {newEmp.EmployeeId}");
            Console.WriteLine($"Salary: {newEmp.MonthlySalary}");
            Console.WriteLine($"Hire Date: {newEmp.HireDate}");
            return true;
        }

        public static void PrintStaff(HighschoolDB context)
        {
            Console.WriteLine("Please choose an option to show:");
            Console.WriteLine("1. All staff");
            Console.WriteLine("2. Teacher");
            Console.WriteLine("3. Administrator");
            Console.WriteLine("4. Principal");
            Console.WriteLine("5. Counselor");
            Console.WriteLine("6. Librarian");
            Console.WriteLine("7. IT-support");

            int.TryParse(Console.ReadLine(), out int staffChoice);

            // Variable to store which title to display
            string titleToShow;

            // Determine the selected title based on user's choice
            if (staffChoice == 1) titleToShow = "All staff";
            else if (staffChoice == 2) titleToShow = "Teacher";
            else if (staffChoice == 3) titleToShow = "Administrator";
            else if (staffChoice == 4) titleToShow = "Principal";
            else if (staffChoice == 5) titleToShow = "Counselor";
            else if (staffChoice == 6) titleToShow = "Librarian";
            else if (staffChoice == 7) titleToShow = "IT Support";
            else
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            List<Employee> employees;
            if (titleToShow == "All staff")
            {
                employees = context.Employees.ToList();
            }
            else
            {
                employees = context.Employees
                    .Where(e => e.Title == titleToShow)
                    .ToList();
            }

            if (titleToShow == "All staff")
            {
                Console.WriteLine("All staff:");
            }
            else
            {
                Console.WriteLine($"{titleToShow}s:");
            }

            foreach (var emp in employees)
            {
                Console.WriteLine($"ID: {emp.EmployeeId} Name: {emp.Name}");
            }

            Console.WriteLine();
        }

        public static void ShowDepartment(HighschoolDB context)
        {

            // Get all departments
            var departments = context.Department
                .Select(d => new { d.DepartmentID, d.Name })
                .ToList();

            if (departments.Count == 0)
            {
                Console.WriteLine("No departments found.");
                return;
            }

            // Show all departments
            Console.WriteLine("Departments:");
            for (int i = 0; i < departments.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {departments[i].Name}");
            }

            Console.WriteLine("\nEnter the number of the department you want to see:");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > departments.Count)
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            var selectedDepartment = departments[choice - 1];

            // Fetch employees in the selected department
            var employeesInDepartment = context.Employees
                .Where(e => e.DepartmentID == selectedDepartment.DepartmentID)
                .Select(e => new { e.Name, e.Title })
                .ToList();

            // Show employees in the selected department
            Console.WriteLine($"\nEmployees in {selectedDepartment.Name} department:");
            foreach (var emp in employeesInDepartment)
            {
                Console.WriteLine($"- {emp.Name} ({emp.Title})");
            }
            Console.WriteLine($"Total employees: {employeesInDepartment.Count}");
        }
    }
}



