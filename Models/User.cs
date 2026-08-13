using System;
using System.Collections.Generic;

namespace SchoolManagementSystem.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int RoleId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreartedDate { get; set; }

    public virtual Role Role { get; set; } = null!;
}
