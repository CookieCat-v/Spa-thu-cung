using Microsoft.EntityFrameworkCore;
using QuanLy.Models;
namespace QuanLy.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Pet> Pets => Set<Pet>();
        public DbSet<PetType> PetTypes => Set<PetType>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<AppointmentDetail> AppointmentDetails => Set<AppointmentDetail>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<User> Users { get; set; }
        public DbSet<RevenueReport> RevenueReports => Set<RevenueReport>();
        public DbSet<RevenueReportItem> RevenueReportItems => Set<RevenueReportItem>();

        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Customer - Pet
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Customer)
                .WithMany(c => c.Pets)
                .HasForeignKey(p => p.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            //Customer - User
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.User)
                .WithOne(u => u.Customer)
                .HasForeignKey<Customer>(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // PetType - Pet
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.PetType)
                .WithMany(pt => pt.Pets)
                .HasForeignKey(p => p.PetTypeId);

            // Customer - Appointment
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Customer)
                .WithMany(c => c.Appointments)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Pet - Appointment
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Pet)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Restrict);

            // Appointment - AppointmentDetail
            modelBuilder.Entity<AppointmentDetail>()
                .HasOne(ad => ad.Appointment)
                .WithMany(a => a.Details)
                .HasForeignKey(ad => ad.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Service - AppointmentDetail
            modelBuilder.Entity<AppointmentDetail>()
                .HasOne(ad => ad.Service)
                .WithMany(s => s.AppointmentDetails)
                .HasForeignKey(ad => ad.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Employee - AppointmentDetail
            modelBuilder.Entity<AppointmentDetail>()
                .HasOne(ad => ad.Employee)
                .WithMany(e => e.AppointmentDetails)
                .HasForeignKey(ad => ad.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            // ServiceCategory - Service
            modelBuilder.Entity<Service>()
                .HasOne(s => s.Category)
                .WithMany(c => c.Services)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }

       
    }
}
