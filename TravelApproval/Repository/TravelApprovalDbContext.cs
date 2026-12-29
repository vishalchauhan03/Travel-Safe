using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TravelApprovalSystem.Repository.Models;

namespace TravelApprovalSystem.Repository;

public partial class TravelApprovalDbContext : DbContext
{
    public TravelApprovalDbContext()
    {
    }

    public TravelApprovalDbContext(DbContextOptions<TravelApprovalDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Approval> Approvals { get; set; }

    public virtual DbSet<TravelRequest> TravelRequests { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<ExceptionLog> ExceptionLogs { get; set; }

    public DbSet<AuditTrail> AuditTrails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Approval>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Approval__3214EC077DEE6788");

            entity.Property(e => e.ActionDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.ActionByNavigation).WithMany(p => p.Approvals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Approvals_Users");

            entity.HasOne(d => d.Request).WithMany(p => p.Approvals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Approvals_TravelRequests");
        });

        modelBuilder.Entity<TravelRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TravelRe__3214EC07BA4829CA");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("Submitted");

            entity.HasOne(d => d.Employee).WithMany(p => p.TravelRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TravelRequests_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC074DD74DE9");
        });

        modelBuilder.Entity<AuditTrail>(entity =>
        {
            entity.HasKey(e => e.AuditID);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
