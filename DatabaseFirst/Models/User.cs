using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models;

public partial class User
{
    [Key]
    [Column("SSN")]
    [StringLength(50)]
    [Unicode(false)]
    public string Ssn { get; set; } = null!;

    [Column("User_Name")]
    [StringLength(20)]
    [Unicode(false)]
    public string UserName { get; set; } = null!;

    [Column("User_Email")]
    [StringLength(50)]
    [Unicode(false)]
    public string? UserEmail { get; set; }

    [Column("Emp_id")]
    public int EmpId { get; set; }

    [InverseProperty("UserSsnNavigation")]
    public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();

    [ForeignKey("EmpId")]
    [InverseProperty("Users")]
    public virtual Employee Emp { get; set; } = null!;

    [InverseProperty("UserSsnNavigation")]
    public virtual ICollection<UserPhone> UserPhones { get; set; } = new List<UserPhone>();
}
