using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class StudentContent
{
    public int StudentContentId { get; set; }

    public int? ContentId { get; set; }

    public int? StudentId { get; set; }

    public bool? IsCompleted { get; set; }

    public DateTime? CompletedDateTime { get; set; }

    public virtual Content? Content { get; set; }

    public virtual User? Student { get; set; }
}
