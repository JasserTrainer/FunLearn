using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class Conservation
{
    public int ConservationId { get; set; }

    public DateTime? CreationDate { get; set; }

    public int? CourseId { get; set; }

    public int? TeacherId { get; set; }

    public int? ParentId { get; set; }

    public virtual Course? Course { get; set; }

    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();

    public virtual User? Parent { get; set; }

    public virtual User? Teacher { get; set; }
}
