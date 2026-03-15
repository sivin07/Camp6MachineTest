using System;
using System.Collections.Generic;

namespace WebApplication1.Models;

public partial class Login
{
    public int LId { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }

    public string? UserType { get; set; }

    public virtual ICollection<UserRegistration> UserRegistrations { get; set; } = new List<UserRegistration>();
}
