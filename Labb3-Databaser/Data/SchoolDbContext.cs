using System;
using System.Collections.Generic;
using Labb3_Databaser.Models;
using Microsoft.EntityFrameworkCore;

namespace Labb3_Databaser.Data;

public partial class SchoolDbContext : DbContext
{
    public SchoolDbContext()
    {
    }

    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<Principal> Principals { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost\\MSSQLSERVER02; Database=SchoolDB; Integrated Security=True; Trust Server Certificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("PK__Admin__719FE488FEB7001F");

            entity.ToTable("Admin");

            entity.HasIndex(e => e.StaffId, "UQ__Admin__96D4AB161CAE0660").IsUnique();

            entity.Property(e => e.AdminId).ValueGeneratedNever();

            entity.HasOne(d => d.Staff).WithOne(p => p.Admin)
                .HasForeignKey<Admin>(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Admin");
        });

        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__Class__CB1927C098A41C72");

            entity.ToTable("Class");

            entity.Property(e => e.ClassId).ValueGeneratedNever();
            entity.Property(e => e.Class1)
                .HasMaxLength(50)
                .HasColumnName("Class");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Classes)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Class");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__Course__C92D71A7E76FD838");

            entity.ToTable("Course");

            entity.Property(e => e.CourseId).ValueGeneratedNever();
            entity.Property(e => e.CourseName).HasMaxLength(50);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId).HasName("PK__Grade__54F87A5706A1524A");

            entity.ToTable("Grade");

            entity.HasIndex(e => new { e.StudentId, e.CourseId }, "UQ__Grade__5E57FC825032702D").IsUnique();

            entity.Property(e => e.GradeId).ValueGeneratedNever();
            entity.Property(e => e.Grade1)
                .HasMaxLength(50)
                .HasColumnName("Grade");

            entity.HasOne(d => d.Course).WithMany(p => p.Grades)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Course_Grade");

            entity.HasOne(d => d.Student).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Student_Grade");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Grades)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Teacher_Grade");
        });

        modelBuilder.Entity<Principal>(entity =>
        {
            entity.HasKey(e => e.PrincipalId).HasName("PK__Principa__EB24D4EFBBFE7874");

            entity.ToTable("Principal");

            entity.HasIndex(e => e.StaffId, "UQ__Principa__96D4AB16231B9976").IsUnique();

            entity.Property(e => e.PrincipalId).ValueGeneratedNever();

            entity.HasOne(d => d.Staff).WithOne(p => p.Principal)
                .HasForeignKey<Principal>(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Principal");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.StaffId).HasName("PK__Staff__96D4AB1746F07A5B");

            entity.Property(e => e.StaffId).HasDefaultValueSql("(NEXT VALUE FOR [dbo].[StaffIdSequence])", "DF_Staff_StaffId");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.StaffRole).HasMaxLength(50);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Student__32C52B998054D6EB");

            entity.ToTable("Student");

            entity.Property(e => e.StudentId).HasDefaultValueSql("(NEXT VALUE FOR [dbo].[StudentIdSequence])", "DF_Student_StudentId");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.SocialNumber).HasMaxLength(50);

            entity.HasOne(d => d.Class).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_StudentClass");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.TeacherId).HasName("PK__Teacher__EDF25964BD746156");

            entity.ToTable("Teacher");

            entity.Property(e => e.TeacherId).ValueGeneratedNever();

            entity.HasOne(d => d.Staff).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.StaffId)
                .HasConstraintName("fk_Staff");
        });
        modelBuilder.HasSequence<int>("StaffIdSequence").StartsAt(7L);
        modelBuilder.HasSequence<int>("StudentIdSequence").StartsAt(6L);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
