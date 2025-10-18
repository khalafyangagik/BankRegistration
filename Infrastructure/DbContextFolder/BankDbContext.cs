using Domain.Models;
using Domain.Models.Bank.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.DbContextFolder
{
    public class BankDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>
    {
        public BankDbContext(DbContextOptions<BankDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=WIN-MAJFK4MKE8V\\SQLEXPRESS01;Database=BankDb;Trusted_Connection=True;"
                );
            }
        }

        // Domain entities
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<BankBranch> BankBranches { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        // AppUser explicitly included
        public DbSet<AppUser> AppUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Customer -> AppUser (One-to-One)
            builder.Entity<Customer>()
                .HasOne(c => c.AppUser)
                .WithOne()
                .HasForeignKey<Customer>(c => c.AppUserId)
                .IsRequired();

            // Employee -> AppUser (One-to-One)
            builder.Entity<Employee>()
                .HasOne(e => e.AppUser)
                .WithOne()
                .HasForeignKey<Employee>(e => e.AppUserId)
                .IsRequired();

            // Employee -> BankBranch (Many-to-One)
            builder.Entity<Employee>()
                .HasOne(e => e.Branch)
                .WithMany(b => b.Employees)
                .HasForeignKey(e => e.BranchId)
                .IsRequired();

            // Appointment -> Customer (Many-to-One)
            builder.Entity<Appointment>()
                .HasOne(a => a.Customer)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.CustomerId)
                .IsRequired();

            // Appointment -> Employee (Many-to-One, optional)
            builder.Entity<Appointment>()
                .HasOne(a => a.Employee)
                .WithMany(e => e.Appointments)
                .HasForeignKey(a => a.EmployeeId)
                .IsRequired(false);

            // AppUser Role property
            builder.Entity<AppUser>()
                .Property(u => u.Role)
                .HasDefaultValue("User")
                .IsRequired();
        }
    }
}
