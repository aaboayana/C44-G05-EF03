using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models;

[Table("Shelf")]
public partial class Shelf
{
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [Column("Floor_num")]
    public int FloorNum { get; set; }

    [InverseProperty("ShelfCodeNavigation")]
    public virtual ICollection<Book> Books { get; set; } = new List<Book>();

    [ForeignKey("FloorNum")]
    [InverseProperty("Shelves")]
    public virtual Floor FloorNumNavigation { get; set; } = null!;
}
