using HighSchool.Labb3.Data;
using HighSchool.Labb3.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HighSchool.Labb3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new HighschoolDB();

            bool running = true;

            while (running)
            {

                Console.WriteLine("Choose an option:");
                Console.WriteLine("1. Show students");
                Console.WriteLine("2. Show students in class");
                Console.WriteLine("3. Add students");
                Console.WriteLine("4. Show staff");
                Console.WriteLine("5. Add staff");
                Console.WriteLine("6. Exit");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid choice, please write an number..");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        PrintStudents(context);
                        Console.WriteLine("Press any key to continue.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 2:
                        PrintStudentClass(context);
                        Console.WriteLine("Press any key to continue.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 3:
                        AddStudent(context);
                        Console.WriteLine("Press any key to continue.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 4:
                        PrintStaff(context);
                        Console.WriteLine("Press any key to continue.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 5:
                        AddStaff(context);
                        Console.WriteLine("Press any key to continue.");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 6:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Please choose a number between 1-6..");
                        Console.ReadKey();
                        Console.Clear();
                        break;

                }
            }
        }

        private static bool AddStaff(HighschoolDB context)
        {
            Console.WriteLine("Please write the following information to add a new employee:");
            Console.Write("First and lastname: ");
            string empName = Console.ReadLine();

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

            // Get the selected title from the list
            // Lists are zero-indexed, so subtract 1 from the user's choice
            string empTitle = titles[titleChoice - 1];

            var newEmp = new Employee();
            newEmp.Name = formattedName;
            newEmp.Title = empTitle;

            context.Employees.Add(newEmp);
            context.SaveChanges();

            Console.WriteLine($"Employee {empName} with title {empTitle} has been added.");
            Console.WriteLine($"Employee ID: {newEmp.EmployeeId}");
            return true;
        }

        private static void PrintStaff(HighschoolDB context)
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

        private static bool AddStudent(HighschoolDB context)
        {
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

        private static bool PrintStudentClass(HighschoolDB context)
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

        private static void PrintStudents(HighschoolDB context)
        {
            Console.WriteLine("Sort students by:");
            Console.WriteLine("1. Firstname");
            Console.WriteLine("2. Lastname");

            int.TryParse(Console.ReadLine(), out int sortChoice);

            Console.WriteLine("Sort order by:");
            Console.WriteLine("1. Ascending");
            Console.WriteLine("2. Descending");

            int.TryParse(Console.ReadLine(), out int orderChoice);

            // Start with a queryable collection of all students
            IQueryable<Student> query = context.Students;
            if (sortChoice == 1)
            {
                if (orderChoice == 1)
                {
                    query = query.OrderBy(s => s.FirstName);
                }
                else
                {
                    query = query.OrderByDescending(s => s.FirstName);
                }
            }
            else
            {
                if (orderChoice == 1)
                {
                    query = query.OrderBy(s => s.LastName);
                }
                else
                {
                    query = query.OrderByDescending(s => s.LastName);
                }
            }

            // Execute the query and get the results as a list
            var students = query.ToList();

            foreach (var s in students)
            {
                Console.WriteLine($"{s.FirstName} {s.LastName}");
            }
        }
    }
}
