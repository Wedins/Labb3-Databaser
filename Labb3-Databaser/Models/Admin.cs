using System;
using System.Collections.Generic;

namespace Labb3_Databaser.Models;

public partial class Admin
{
    public int AdminId { get; set; }

    public int StaffId { get; set; }

    public virtual Staff Staff { get; set; } = null!;
}
