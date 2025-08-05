using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class StudentQuestionAnswer
{
    public int StudentQuestionAnswerId { get; set; }

    public int? QuestionId { get; set; }

    public int? StudentId { get; set; }

    public bool? IsCorrect { get; set; }

    public double? Mark { get; set; }

    public string? Note { get; set; }

    public string? Answer { get; set; }

    public virtual Question? Question { get; set; }

    public virtual User? Student { get; set; }
}
