using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public double? Price { get; set; }

    public DateTime? CreationDate { get; set; }

    public int? CategoryId { get; set; }

    public string? Image { get; set; }

    public int? TeacherId { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<Conservation> Conservations { get; set; } = new List<Conservation>();

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual User? Teacher { get; set; }
}
