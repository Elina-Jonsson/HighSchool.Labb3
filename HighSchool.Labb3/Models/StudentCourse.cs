using System;
using System.Collections.Generic;

namespace HighSchool.Labb3.Models;

public partial class StudentCourse
{
    public int StudentCourseId { get; set; }

    public int? Grade { get; set; }

    public int? GradedBy { get; set; }

    public DateOnly? DateOfGrade { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Employee? GradedByNavigation { get; set; }

    public virtual Student Student { get; set; } = null!;
}
