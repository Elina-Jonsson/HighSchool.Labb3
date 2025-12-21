using System;
using System.Collections.Generic;

namespace HighSchool.Labb3.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string Title { get; set; } = null!;

    public string Name { get; set; } = null!;

    public virtual ICollection<ClassTeacher> ClassTeachers { get; set; } = new List<ClassTeacher>();

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}
