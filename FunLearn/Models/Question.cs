using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class Question
{
    public int QuestionId { get; set; }

    public string? Title { get; set; }

    public string? ImagePath { get; set; }

    public string? AudioPath { get; set; }

    public string? VideoPath { get; set; }

    public string? Description { get; set; }

    public bool? IsMultipleChoice { get; set; }

    public string? Answer1 { get; set; }

    public string? Answer2 { get; set; }

    public string? Answer3 { get; set; }

    public string? Answer4 { get; set; }

    public int? ContentId { get; set; }

    public string? CorrectAnswer { get; set; }

    public string? ExerciseType { get; set; }

    public string? Pair1 { get; set; }

    public string? Pair2 { get; set; }

    public virtual ICollection<StudentQuestionAnswer> StudentQuestionAnswers { get; set; } = new List<StudentQuestionAnswer>();
}
