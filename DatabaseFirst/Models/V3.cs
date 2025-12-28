using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models;

[Keyless]
public partial class V3
{
    [Column("Shelf_code")]
    [StringLength(3)]
    [Unicode(false)]
    public string ShelfCode { get; set; } = null!;
}
