using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models;

[Table("Employee")]
public partial class Employee
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Fname { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Lname { get; set; } = null!;

    [Column("phone")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Address { get; set; }

    [Column("DOB")]
    public DateOnly? Dob { get; set; }

    public int? Salary { get; set; }

    public int? Bouns { get; set; }

    [Column("Super_id")]
    public int? SuperId { get; set; }

    [Column("Floor_no")]
    public int? FloorNo { get; set; }

    [InverseProperty("Emp")]
    public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();

    [ForeignKey("FloorNo")]
    [InverseProperty("Employees")]
    public virtual Floor? FloorNoNavigation { get; set; }

    [InverseProperty("Mg")]
    public virtual ICollection<Floor> Floors { get; set; } = new List<Floor>();

    [InverseProperty("Super")]
    public virtual ICollection<Employee> InverseSuper { get; set; } = new List<Employee>();

    [ForeignKey("SuperId")]
    [InverseProperty("InverseSuper")]
    public virtual Employee? Super { get; set; }

    [InverseProperty("Emp")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
