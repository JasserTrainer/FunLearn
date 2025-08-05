using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class Content
{
    public int ContentId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? ContentLevel { get; set; }

    public bool? IsFree { get; set; }

    public bool? IsHaveQuestion { get; set; }

    public int? CourseId { get; set; }

    public int? QuestionCount { get; set; }

    public int? ContentSerial { get; set; }

    public int? ContentTypeId { get; set; }

    public string? AttachmentPath { get; set; }

    public virtual ContentType? ContentType { get; set; }

    public virtual ICollection<StudentContent> StudentContents { get; set; } = new List<StudentContent>();
}
