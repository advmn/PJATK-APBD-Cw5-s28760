using Microsoft.EntityFrameworkCore;
using WebAppHospital.Models;

namespace WebAppHospital.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Patient>  Patients { get; set; }
    public DbSet<Bed> Beds { get; set; }
    public DbSet<Admission> Admissions { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<BedType> BedTypes { get; set; }
    public DbSet<BedAssignment> BedAssignments { get; set; }
    public DbSet<Ward> Wards { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>()
            .HasKey(p => p.Pesel);
        // Patient ma string PK
        modelBuilder.Entity<Patient>()
            .Property(p => p.Pesel)
            .HasColumnType("char(11)");
        
        modelBuilder.Entity<Room>()
            .HasKey(r => r.Id);
        // Room ma string PK varchar(4)
        modelBuilder.Entity<Room>()
            .Property(r => r.Id)
            .HasColumnType("varchar(4)");
        
        // Admission → Patient (po Peselu)
        modelBuilder.Entity<Admission>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Admissions)
            .HasForeignKey(a => a.PatientPesel);
        
        // Admission → Ward
        modelBuilder.Entity<Admission>()
            .HasOne(a => a.Ward)
            .WithMany(w => w.Admissions)
            .HasForeignKey(a => a.WardId);
        
        // Room → Ward
        modelBuilder.Entity<Room>()
            .HasOne(r => r.Ward)
            .WithMany(w => w.Rooms)
            .HasForeignKey(r => r.WardId);
        
        // Bed → Room
        modelBuilder.Entity<Bed>()
            .HasOne(b => b.Room)
            .WithMany(r => r.Beds)
            .HasForeignKey(b => b.RoomId);
        
        // Bed → BedType
        modelBuilder.Entity<Bed>()
            .HasOne(b => b.BedType)
            .WithMany(bt => bt.Beds)
            .HasForeignKey(b => b.BedTypeId);
        
        // BedAssignment → Patient
        modelBuilder.Entity<BedAssignment>()
            .HasOne(ba => ba.Patient)
            .WithMany(p => p.BedAssignments)
            .HasForeignKey(ba => ba.PatientPesel);
        
        // BedAssignment → Bed
        modelBuilder.Entity<BedAssignment>()
            .HasOne(ba => ba.Bed)
            .WithMany(b => b.BedAssignments)
            .HasForeignKey(ba => ba.BedId);
    }
}