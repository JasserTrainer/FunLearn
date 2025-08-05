using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class StudentCourse
{
    public int StudentCourseId { get; set; }

    public int? CourseId { get; set; }

    public int? StudentId { get; set; }

    public DateTime? RegistrationDate { get; set; }

    public virtual Course? Course { get; set; }

    public virtual User? Student { get; set; }
}
