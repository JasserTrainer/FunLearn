using System;
using System.Collections.Generic;

namespace FunLearn.Models;

public partial class UserType
{
    public int UserTypeId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
