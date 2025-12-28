using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models;

[Table("Floor")]
public partial class Floor
{
    [Key]
    public int Number { get; set; }

    [Column("Num_blocks")]
    public int NumBlocks { get; set; }

    [Column("MG_ID")]
    public int? MgId { get; set; }

    [Column("Hiring_Date")]
    public DateOnly? HiringDate { get; set; }

    [InverseProperty("FloorNoNavigation")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    [ForeignKey("MgId")]
    [InverseProperty("Floors")]
    public virtual Employee? Mg { get; set; }

    [InverseProperty("FloorNumNavigation")]
    public virtual ICollection<Shelf> Shelves { get; set; } = new List<Shelf>();
}
