using System;
using System.Collections.Generic;
using DatabaseFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirst.Context;

public partial class MyDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=Library;User Id=SA;Password=Mohamed.faisal8114;TrustServerCertificate=True;");
    }

    public MyDbContext()
        
    {
    }

    public virtual DbSet<AlexAndCairoEmp> AlexAndCairoEmps { get; set; }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Borrowing> Borrowings { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Floor> Floors { get; set; }

    public virtual DbSet<Publisher> Publishers { get; set; }

    public virtual DbSet<ReturnedBook> ReturnedBooks { get; set; }

    public virtual DbSet<Shelf> Shelves { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserPhone> UserPhones { get; set; }

    public virtual DbSet<V2> V2s { get; set; }

    public virtual DbSet<V2006Check> V2006Checks { get; set; }

    public virtual DbSet<V3> V3s { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AlexAndCairoEmp>(entity =>
        {
            entity.ToView("AlexAndCairoEmp");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasOne(d => d.Cat).WithMany(p => p.Books)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Book_Category");

            entity.HasOne(d => d.Publisher).WithMany(p => p.Books)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Book_Publisher");

            entity.HasOne(d => d.ShelfCodeNavigation).WithMany(p => p.Books)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Book_Shelf");

            entity.HasMany(d => d.Authors).WithMany(p => p.Books)
                .UsingEntity<Dictionary<string, object>>(
                    "BookAuthor",
                    r => r.HasOne<Author>().WithMany()
                        .HasForeignKey("AuthorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Book_Author_Author"),
                    l => l.HasOne<Book>().WithMany()
                        .HasForeignKey("BookId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Book_Author_Book"),
                    j =>
                    {
                        j.HasKey("BookId", "AuthorId");
                        j.ToTable("Book_Author");
                        j.IndexerProperty<int>("BookId").HasColumnName("Book_id");
                        j.IndexerProperty<int>("AuthorId").HasColumnName("Author_id");
                    });
        });

        modelBuilder.Entity<Borrowing>(entity =>
        {
            entity.HasOne(d => d.Book).WithMany(p => p.Borrowings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Borrowing_Book");

            entity.HasOne(d => d.Emp).WithMany(p => p.Borrowings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Borrowing_Employee");

            entity.HasOne(d => d.UserSsnNavigation).WithMany(p => p.Borrowings)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Borrowing_User");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employee", tb => tb.HasTrigger("trg_PreventeAllEmployeeChanges"));

            entity.HasOne(d => d.FloorNoNavigation).WithMany(p => p.Employees).HasConstraintName("FK_Employee_Floor");

            entity.HasOne(d => d.Super).WithMany(p => p.InverseSuper).HasConstraintName("FK_Employee_Employee");
        });

        modelBuilder.Entity<Floor>(entity =>
        {
            entity.Property(e => e.Number).ValueGeneratedNever();

            entity.HasOne(d => d.Mg).WithMany(p => p.Floors).HasConstraintName("FK_Floor_Employee");
        });

        modelBuilder.Entity<ReturnedBook>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_SimpleLateFee"));
        });

        modelBuilder.Entity<Shelf>(entity =>
        {
            entity.HasOne(d => d.FloorNumNavigation).WithMany(p => p.Shelves)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Shelf_Floor");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Ssn).HasName("PK_User");

            entity.HasOne(d => d.Emp).WithMany(p => p.Users)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_Employee");
        });

        modelBuilder.Entity<UserPhone>(entity =>
        {
            entity.HasOne(d => d.UserSsnNavigation).WithMany(p => p.UserPhones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_phones_User");
        });

        modelBuilder.Entity<V2>(entity =>
        {
            entity.ToView("V2");
        });

        modelBuilder.Entity<V2006Check>(entity =>
        {
            entity.ToView("v_2006_check");
        });

        modelBuilder.Entity<V3>(entity =>
        {
            entity.ToView("V3");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
