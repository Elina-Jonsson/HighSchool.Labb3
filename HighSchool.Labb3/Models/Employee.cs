using System;
using System.Collections.Generic;

namespace HighSchool.Labb3.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string Title { get; set; } = null!;

    public string Name { get; set; } = null!;
    public decimal MonthlySalary { get; set; }
    public DateTime HireDate { get; set; }

    public int DepartmentID { get; set; }

    public Department ?Department { get; set; }

    public virtual ICollection<ClassTeacher> ClassTeachers { get; set; } = new List<ClassTeacher>();

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}
