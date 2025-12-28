using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models;

[Keyless]
public partial class AlexAndCairoEmp
{
    [Column("Full Name")]
    [StringLength(101)]
    [Unicode(false)]
    public string FullName { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    public int? Salary { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Address { get; set; }
}
