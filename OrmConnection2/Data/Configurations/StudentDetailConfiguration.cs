using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrmConnection2.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrmConnection2.Data.Configurations
{
    public class StudentDetailConfiguration
    {
        public void Configure(EntityTypeBuilder<StudentDetail> builder)
        {
            builder.ToTable("StudentDetails");
            builder.HasKey(sd => sd.Id);
            builder.Property(sd => sd.Address)
                   .IsRequired()
                   .HasMaxLength(200);
            builder.Property(sd => sd.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(15);
            builder.HasOne(sd => sd.Student)
                   .WithMany(s => s.StudentDetails)
                   .HasForeignKey(sd => sd.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
