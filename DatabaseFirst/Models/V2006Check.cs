using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models;

[Keyless]
public partial class V2006Check
{
    [Column("MG_ID")]
    public int? MgId { get; set; }

    public int Number { get; set; }

    [Column("Num_blocks")]
    public int NumBlocks { get; set; }

    [Column("Hiring_Date")]
    public DateOnly? HiringDate { get; set; }
}
