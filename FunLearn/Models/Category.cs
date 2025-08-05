using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class Category
{
    public int CategotyId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
