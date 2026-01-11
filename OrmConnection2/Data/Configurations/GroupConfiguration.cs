using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using OrmConnection2.Models;
using Group = OrmConnection2.Models.Group;
namespace OrmConnection2.Data.Configurations
{
    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.ToTable("Groups");
            builder.HasKey(g => g.Id);
            builder.Property(g => g.Name)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(g => g.Limit)
                   .IsRequired();
            builder.HasKey(g => g.Id);
        }
    }
}
