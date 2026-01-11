using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrmConnection2.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrmConnection2.Data.Configurations
{
    public class StudentConfiguration
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Students");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Name)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(s => s.Age)
                   .IsRequired();
            builder.HasOne(s => s.Group)
                   .WithMany(g => g.Students)
                   .HasForeignKey(s => s.GroupId)
                   .OnDelete(DeleteBehavior.SetNull);
            builder.HasMany(s => s.StudentDetails)
                   .WithOne(sd => sd.Student)
                   .HasForeignKey(sd => sd.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
