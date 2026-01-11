using Microsoft.EntityFrameworkCore;
using OrmConnection2.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Group = OrmConnection2.Models.Group;

namespace OrmConnection2.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<StudentDetail> StudentDetails { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=SUN08\\MAIN;Database=OrmLoadingClass;Trusted_Connection=True;TrustServerCertificate=True;");
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new Configurations.GroupConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
