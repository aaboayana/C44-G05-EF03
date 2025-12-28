using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DatabaseFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst;

[Table("Book")]
public partial class Book
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Title { get; set; } = null!;

    [Column("Cat_id")]
    public int CatId { get; set; }

    [Column("Publisher_id")]
    public int PublisherId { get; set; }

    [Column("Shelf_code")]
    [StringLength(3)]
    [Unicode(false)]
    public string ShelfCode { get; set; } = null!;

    [Column("test")]
    public int? Test { get; set; }

    [InverseProperty("Book")]
    public virtual ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();

    [ForeignKey("CatId")]
    [InverseProperty("Books")]
    public virtual Category Cat { get; set; } = null!;

    [ForeignKey("PublisherId")]
    [InverseProperty("Books")]
    public virtual Publisher Publisher { get; set; } = null!;

    [ForeignKey("ShelfCode")]
    [InverseProperty("Books")]
    public virtual Shelf ShelfCodeNavigation { get; set; } = null!;

    [ForeignKey("BookId")]
    [InverseProperty("Books")]
    public virtual ICollection<Author> Authors { get; set; } = new List<Author>();
}
