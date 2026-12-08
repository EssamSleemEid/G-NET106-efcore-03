using G_NET106_efcore_03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET106_efcore_03.Configurations
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        void IEntityTypeConfiguration<Instructor>.Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.FullName)
                .IsRequired()
                .HasMaxLength(150);
            builder.Property(i => i.Email)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(i => i.Bio)
                .IsRequired(false)
                .HasMaxLength(500);
            builder.Property(i => i.JoinedDate)
                .IsRequired();
        }
    }
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        void IEntityTypeConfiguration<Category>.Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(c => c.Description)
                .IsRequired(false)
                .HasMaxLength(500);

            builder.HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        void IEntityTypeConfiguration<Course>.Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Title)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(c => c.Description)
                .IsRequired(false)
                .HasMaxLength(1000);
            builder.Property(c => c.Price)
                .IsRequired()
                .HasPrecision(10, 2);
            builder.Property(c => c.Level)
                .IsRequired();
            builder.Property(c => c.IsPublished)
                .IsRequired();
            builder.Property(c => c.PublishedDate)
                .IsRequired(false);
            builder.HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(c => c.Category)
                .WithMany(cat => cat.Courses)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        void IEntityTypeConfiguration<Student>.Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.FullName)
                .IsRequired()
                .HasMaxLength(150);
            builder.Property(s => s.Email)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(s => s.DateOfBirth)
                .IsRequired();
        }
    }
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        void IEntityTypeConfiguration<Enrollment>.Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(e => new { e.StudentId, e.CourseId });
            builder.Property(e => e.EnrollmentDate)
                .IsRequired();
            builder.Property(e => e.ProgressPercentage)
                .IsRequired();
            builder.Property(e => e.Status)
                .IsRequired();
            builder.Property(e => e.FinalGrade)
                .IsRequired(false)
                .HasPrecision(5, 2);
            builder.HasOne(e => e.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
