using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class ContentType
{
    public int ContentTypeId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Content> Contents { get; set; } = new List<Content>();
}
