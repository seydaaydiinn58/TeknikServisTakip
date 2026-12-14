using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.Data;

public partial class TeknikServisDbContext : DbContext
{
    public TeknikServisDbContext(DbContextOptions<TeknikServisDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Device> Devices { get; set; }

    public virtual DbSet<DeviceCategory> DeviceCategories { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<ServiceLog> ServiceLogs { get; set; }

    public virtual DbSet<ServiceStatus> ServiceStatuses { get; set; }

    public virtual DbSet<ServiceTicket> ServiceTickets { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.DeviceId).HasName("devices_pkey");

            entity.ToTable("devices");

            entity.HasIndex(e => e.SerialNumber, "devices_serial_number_key").IsUnique();

            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.Brand)
                .HasMaxLength(60)
                .HasColumnName("brand");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Model)
                .HasMaxLength(80)
                .HasColumnName("model");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(100)
                .HasColumnName("serial_number");
            entity.Property(e => e.WarrantyEndDate).HasColumnName("warranty_end_date");

            entity.HasOne(d => d.Category).WithMany(p => p.Devices)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("devices_category_id_fkey");

            entity.HasOne(d => d.Owner).WithMany(p => p.Devices)
                .HasForeignKey(d => d.OwnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("devices_owner_id_fkey");
        });

        modelBuilder.Entity<DeviceCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("device_categories_pkey");

            entity.ToTable("device_categories");

            entity.HasIndex(e => e.CategoryName, "device_categories_category_name_key").IsUnique();

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(80)
                .HasColumnName("category_name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.RoleName, "roles_role_name_key").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleName)
                .HasMaxLength(30)
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<ServiceLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("service_logs_pkey");

            entity.ToTable("service_logs");

            entity.Property(e => e.LogId).HasColumnName("log_id");
            entity.Property(e => e.AuthorId).HasColumnName("author_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.PartsUsed)
                .HasMaxLength(255)
                .HasColumnName("parts_used");
            entity.Property(e => e.ServiceFee)
                .HasPrecision(10, 2)
                .HasDefaultValueSql("0.00")
                .HasColumnName("service_fee");
            entity.Property(e => e.TicketId).HasColumnName("ticket_id");

            entity.HasOne(d => d.Author).WithMany(p => p.ServiceLogs)
                .HasForeignKey(d => d.AuthorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("service_logs_author_id_fkey");

            entity.HasOne(d => d.Ticket).WithMany(p => p.ServiceLogs)
                .HasForeignKey(d => d.TicketId)
                .HasConstraintName("service_logs_ticket_id_fkey");
        });

        modelBuilder.Entity<ServiceStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("service_statuses_pkey");

            entity.ToTable("service_statuses");

            entity.HasIndex(e => e.StatusName, "service_statuses_status_name_key").IsUnique();

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.StatusName)
                .HasMaxLength(40)
                .HasColumnName("status_name");
        });

        modelBuilder.Entity<ServiceTicket>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("service_tickets_pkey");

            entity.ToTable("service_tickets");

            entity.Property(e => e.TicketId).HasColumnName("ticket_id");
            entity.Property(e => e.CompletedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("completed_at");
            entity.Property(e => e.ConsumerFeedback).HasColumnName("consumer_feedback");
            entity.Property(e => e.ConsumerId).HasColumnName("consumer_id");
            entity.Property(e => e.ConsumerRating).HasColumnName("consumer_rating");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.IssueDescription).HasColumnName("issue_description");
            entity.Property(e => e.IssueTitle)
                .HasMaxLength(150)
                .HasColumnName("issue_title");
            entity.Property(e => e.Priority)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Normal'::character varying")
                .HasColumnName("priority");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.TechnicianId).HasColumnName("technician_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Consumer).WithMany(p => p.ServiceTicketConsumers)
                .HasForeignKey(d => d.ConsumerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("service_tickets_consumer_id_fkey");

            entity.HasOne(d => d.Device).WithMany(p => p.ServiceTickets)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("service_tickets_device_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.ServiceTickets)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("service_tickets_status_id_fkey");

            entity.HasOne(d => d.Technician).WithMany(p => p.ServiceTicketTechnicians)
                .HasForeignKey(d => d.TechnicianId)
                .HasConstraintName("service_tickets_technician_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(120)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(100)
                .HasColumnName("full_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_role_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
