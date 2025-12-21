using System;
using System.Collections.Generic;

namespace HighSchool.Labb3.Models;

public partial class Class
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!;

    public virtual ICollection<ClassTeacher> ClassTeachers { get; set; } = new List<ClassTeacher>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
