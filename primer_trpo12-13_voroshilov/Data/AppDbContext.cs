using Microsoft.EntityFrameworkCore;

using primer_trpo12_13_voroshilov.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace primer_trpo12_13_voroshilov.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Passport> Passports { get; set; }
        public DbSet<Group> Groups { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=sql.ects;Database=SchoolDB_voroshilov;User Id = student_08; Password = student_08; TrustServerCertificate = True; ");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                        .HasOne(s => s.Passport)
                        .WithOne(ps => ps.Student)
                        .HasForeignKey<Passport>(ps => ps.StudentId);

            modelBuilder.Entity<Group>() // отношение один-ко-многим
                        .HasMany(g => g.Students)
                        .WithOne(s => s.Group)
                        .HasForeignKey(s => s.GroupId);
        }
    }
}
