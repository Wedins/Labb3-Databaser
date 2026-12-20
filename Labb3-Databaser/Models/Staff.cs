using System;
using System.Collections.Generic;

namespace Labb3_Databaser.Models;

public partial class Staff
{
    public int StaffId { get; set; }

    public string StaffRole { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public virtual Admin? Admin { get; set; }

    public virtual Principal? Principal { get; set; }

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
