using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models;

[Keyless]
public partial class ReturnedBook
{
    [Column("UserSSN")]
    public int? UserSsn { get; set; }

    public int? BookId { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    [Column("fees")]
    public double? Fees { get; set; }
}
