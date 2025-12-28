using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Models;

[PrimaryKey("UserSsn", "PhoneNum")]
[Table("User_phones")]
public partial class UserPhone
{
    [Key]
    [Column("User_ssn")]
    [StringLength(50)]
    [Unicode(false)]
    public string UserSsn { get; set; } = null!;

    [Key]
    [Column("Phone_num")]
    [StringLength(11)]
    [Unicode(false)]
    public string PhoneNum { get; set; } = null!;

    [ForeignKey("UserSsn")]
    [InverseProperty("UserPhones")]
    public virtual User UserSsnNavigation { get; set; } = null!;
}
