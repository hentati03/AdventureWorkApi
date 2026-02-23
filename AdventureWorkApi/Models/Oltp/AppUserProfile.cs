using System;
using System.Collections.Generic;

namespace AdventureWorkApi.Models.Oltp;

public partial class AppUserProfile
{
    public int BusinessEntityId { get; set; }

    public string Role { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime? LastLoginDate { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual Person BusinessEntity { get; set; } = null!;
}
