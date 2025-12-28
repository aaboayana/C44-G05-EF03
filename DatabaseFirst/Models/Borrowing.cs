using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models;

[PrimaryKey("BookId", "BorrowDate")]
[Table("Borrowing")]
public partial class Borrowing
{
    [Column("Emp_id")]
    public int EmpId { get; set; }

    [Key]
    [Column("Book_id")]
    public int BookId { get; set; }

    [Column("User_ssn")]
    [StringLength(50)]
    [Unicode(false)]
    public string UserSsn { get; set; } = null!;

    [Key]
    [Column("Borrow_date")]
    public DateOnly BorrowDate { get; set; }

    [Column("Due_date")]
    public DateOnly DueDate { get; set; }

    public int? Amount { get; set; }

    [ForeignKey("BookId")]
    [InverseProperty("Borrowings")]
    public virtual Book Book { get; set; } = null!;

    [ForeignKey("EmpId")]
    [InverseProperty("Borrowings")]
    public virtual Employee Emp { get; set; } = null!;

    [ForeignKey("UserSsn")]
    [InverseProperty("Borrowings")]
    public virtual User UserSsnNavigation { get; set; } = null!;
}
