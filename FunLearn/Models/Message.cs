using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class Message
{
    public int MessageId { get; set; }

    public int? ConservationId { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public DateTime? CreationDate { get; set; }

    public virtual Conservation? Conservation { get; set; }
}
