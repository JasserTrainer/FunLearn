using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public string? VisaNumber { get; set; }

    public string? Code { get; set; }

    public DateTime? ExpireDate { get; set; }

    public double? Balance { get; set; }

    public string? CardHolder { get; set; }
}
