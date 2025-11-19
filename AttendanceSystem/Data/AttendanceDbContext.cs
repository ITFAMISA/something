using Microsoft.EntityFrameworkCore;
using AttendanceSystem.Models;
using AttendanceSystem.Models.Enums;

namespace AttendanceSystem.Data
{
    public class AttendanceDbContext : DbContext
    {
        public AttendanceDbContext(DbContextOptions<AttendanceDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Printer> Printers { get; set; }
        public DbSet<TicketTemplate> TicketTemplates { get; set; }
        public DbSet<AttendanceLog> AttendanceLogs { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Employee Configuration
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasIndex(e => e.EmployeeId).IsUnique();
                entity.HasIndex(e => e.Email);

                entity.HasOne(e => e.Department)
                    .WithMany(d => d.Employees)
                    .HasForeignKey(e => e.DepartmentId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.Property(e => e.Status)
                    .HasConversion<int>();
            });

            // AttendanceRecord Configuration
            modelBuilder.Entity<AttendanceRecord>(entity =>
            {
                entity.HasIndex(e => e.CheckTime);
                entity.HasIndex(e => new { e.EmployeeId, e.CheckTime });

                entity.HasOne(a => a.Employee)
                    .WithMany(e => e.AttendanceRecords)
                    .HasForeignKey(a => a.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.Device)
                    .WithMany(d => d.AttendanceRecords)
                    .HasForeignKey(a => a.DeviceId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.Property(a => a.CheckType)
                    .HasConversion<int>();

                entity.Property(a => a.VerifyMode)
                    .HasConversion<int>();

                entity.Property(a => a.Status)
                    .HasConversion<int>();

                entity.Property(a => a.Temperature)
                    .HasPrecision(5, 2);
            });

            // Device Configuration
            modelBuilder.Entity<Device>(entity =>
            {
                entity.HasIndex(e => e.IpAddress);
                entity.HasIndex(e => e.SerialNumber);
            });

            // Schedule Configuration
            modelBuilder.Entity<Schedule>(entity =>
            {
                entity.HasIndex(e => new { e.EmployeeId, e.DayOfWeek });

                entity.HasOne(s => s.Employee)
                    .WithMany(e => e.Schedules)
                    .HasForeignKey(s => s.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.Property(s => s.DayOfWeek)
                    .HasConversion<int>();
            });

            // Printer Configuration
            modelBuilder.Entity<Printer>(entity =>
            {
                entity.HasOne(p => p.Device)
                    .WithMany(d => d.Printers)
                    .HasForeignKey(p => p.DeviceId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.Property(p => p.ConnectionType)
                    .HasConversion<int>();
            });

            // User Configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email);

                entity.Property(u => u.Role)
                    .HasConversion<int>();
            });

            // Department Configuration
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasIndex(e => e.Name);
            });

            // AttendanceLog Configuration
            modelBuilder.Entity<AttendanceLog>(entity =>
            {
                entity.HasIndex(e => e.CreatedAt);
                entity.HasIndex(e => e.ActionType);
            });

            // TicketTemplate Configuration
            modelBuilder.Entity<TicketTemplate>(entity =>
            {
                entity.HasIndex(e => e.IsDefault);
            });

            // Seed default data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed default admin user (password: admin123)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    FullName = "Administrador del Sistema",
                    Email = "admin@empresa.com",
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                }
            );

            // Seed default department
            modelBuilder.Entity<Department>().HasData(
                new Department
                {
                    Id = 1,
                    Name = "General",
                    Description = "Departamento General",
                    CreatedAt = DateTime.Now
                }
            );

            // Seed default ticket template
            modelBuilder.Entity<TicketTemplate>().HasData(
                new TicketTemplate
                {
                    Id = 1,
                    Name = "Minimalista",
                    HeaderText = "",
                    FooterText = "",
                    IncludeLogo = false,
                    IncludePhoto = false,
                    FontSize = 10,
                    IsDefault = true
                }
            );
        }
    }
}
