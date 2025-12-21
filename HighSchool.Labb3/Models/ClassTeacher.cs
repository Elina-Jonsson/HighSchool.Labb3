using System;
using System.Collections.Generic;

namespace HighSchool.Labb3.Models;

public partial class ClassTeacher
{
    public int ClassTeacherId { get; set; }

    public int ClassId { get; set; }

    public int EmployeeId { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
