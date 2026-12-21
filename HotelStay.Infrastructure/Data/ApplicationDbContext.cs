using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<RoomType> RoomTypes { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Guest> Guests { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<ReservationService> ReservationServices { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<StatusHistory> StatusHistory { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<CleaningLog> CleaningLogs { get; set; }
    public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }
    public DbSet<RoomBlock> RoomBlocks { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── таблицы ──
        modelBuilder.Entity<RoomType>().ToTable("roomtypes");
        modelBuilder.Entity<Room>().ToTable("rooms");
        modelBuilder.Entity<Guest>().ToTable("guests");
        modelBuilder.Entity<Reservation>().ToTable("reservations");
        modelBuilder.Entity<Service>().ToTable("services");
        modelBuilder.Entity<ReservationService>().ToTable("reservationservices");
        modelBuilder.Entity<Payment>().ToTable("payments");
        modelBuilder.Entity<StatusHistory>().ToTable("statushistory");
        modelBuilder.Entity<Review>().ToTable("reviews");
        modelBuilder.Entity<CleaningLog>().ToTable("cleaninglogs");
        modelBuilder.Entity<MaintenanceRequest>().ToTable("maintenancerequests");
        modelBuilder.Entity<RoomBlock>().ToTable("roomblocks");
        modelBuilder.Entity<AuditLog>().ToTable("auditlogs");
        modelBuilder.Entity<Notification>().ToTable("notifications");

        // ── уникальность ──
        modelBuilder.Entity<RoomType>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Room>().HasIndex(x => x.RoomNumber).IsUnique();
        modelBuilder.Entity<Guest>().HasIndex(x => x.Phone).IsUnique();
        modelBuilder.Entity<Review>().HasIndex(x => x.ReservationId).IsUnique();
        modelBuilder.Entity<RoomBlock>().HasIndex(x => new { x.RoomId, x.StartDate, x.EndDate });
        modelBuilder.Entity<Notification>().HasIndex(x => new { x.GuestId, x.IsRead });
        modelBuilder.Entity<AuditLog>().HasIndex(x => x.CreatedAt);

        // ── индексы для поиска и проверки пересечений ──
        modelBuilder.Entity<Reservation>().HasIndex(x => new { x.RoomId, x.CheckInDate, x.CheckOutDate });
        modelBuilder.Entity<Reservation>().HasIndex(x => x.Status);
        modelBuilder.Entity<Reservation>().HasIndex(x => x.GuestId);

        // ── значения по умолчанию ──
        modelBuilder.Entity<RoomType>().Property(x => x.Description).HasColumnType("text");
        modelBuilder.Entity<Room>().Property(x => x.IsActive).HasDefaultValue(true).ValueGeneratedNever();
        modelBuilder.Entity<Room>().Property(x => x.NeedsCleaning).HasDefaultValue(false).ValueGeneratedNever();
        modelBuilder.Entity<Service>().Property(x => x.IsActive).HasDefaultValue(true).ValueGeneratedNever();

        // ── связи, везде Restrict ──
        modelBuilder.Entity<Room>()
            .HasOne(r => r.RoomType).WithMany(t => t.Rooms)
            .HasForeignKey(r => r.RoomTypeId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Room).WithMany(x => x.Reservations)
            .HasForeignKey(r => r.RoomId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Guest).WithMany(g => g.Reservations)
            .HasForeignKey(r => r.GuestId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReservationService>()
            .HasOne(rs => rs.Reservation).WithMany(r => r.Services)
            .HasForeignKey(rs => rs.ReservationId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ReservationService>()
            .HasOne(rs => rs.Service).WithMany(s => s.ReservationServices)
            .HasForeignKey(rs => rs.ServiceId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Reservation).WithMany(r => r.Payments)
            .HasForeignKey(p => p.ReservationId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StatusHistory>()
            .HasOne(h => h.Reservation).WithMany(r => r.History)
            .HasForeignKey(h => h.ReservationId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Reservation).WithMany()
            .HasForeignKey(r => r.ReservationId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Guest).WithMany()
            .HasForeignKey(r => r.GuestId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Room).WithMany()
            .HasForeignKey(r => r.RoomId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CleaningLog>()
            .HasOne(l => l.Room).WithMany()
            .HasForeignKey(l => l.RoomId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MaintenanceRequest>()
            .HasOne(m => m.Room).WithMany()
            .HasForeignKey(m => m.RoomId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RoomBlock>()
            .HasOne(b => b.Room).WithMany()
            .HasForeignKey(b => b.RoomId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.Guest).WithMany()
            .HasForeignKey(n => n.GuestId).OnDelete(DeleteBehavior.Restrict);

        // ── начальные типы номеров ──
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        modelBuilder.Entity<RoomType>().HasData(
            new RoomType { Id = 1, Name = "Standard", Description = "Standard room", BasePrice = 50m, Capacity = 2, CreatedAt = seedDate, UpdatedAt = seedDate },
            new RoomType { Id = 2, Name = "Deluxe", Description = "Deluxe room", BasePrice = 90m, Capacity = 3, CreatedAt = seedDate, UpdatedAt = seedDate },
            new RoomType { Id = 3, Name = "Suite", Description = "Suite", BasePrice = 150m, Capacity = 4, CreatedAt = seedDate, UpdatedAt = seedDate });

        ApplyNamingAndTypes(modelBuilder);
    }

    /// <summary>
    /// Имена колонок строчными буквами без символа «_» (CheckInDate → checkindate),
    /// DECIMAL(10,2), DATE для дат проживания и CURRENT_TIMESTAMP для служебных дат.
    /// </summary>
    private static void ApplyNamingAndTypes(ModelBuilder modelBuilder)
    {
        var domainNamespace = typeof(Room).Namespace;

        foreach (var entityType in modelBuilder.Model.GetEntityTypes().Where(e => e.ClrType.Namespace == domainNamespace))
        {
            foreach (var property in entityType.GetProperties())
            {
                property.SetColumnName(property.Name.ToLowerInvariant());

                if (property.ClrType == typeof(decimal))
                {
                    property.SetPrecision(10);
                    property.SetScale(2);
                }

                if (property.Name is "CheckInDate" or "CheckOutDate")
                {
                    property.SetColumnType("date");
                }
                else if (property.ClrType == typeof(DateTime))
                {
                    property.SetColumnType("timestamp without time zone");

                    if (property.Name is "CreatedAt" or "UpdatedAt" or "ChangedAt")
                        property.SetDefaultValueSql("CURRENT_TIMESTAMP");
                }
            }
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ChangeTracker.DetectChanges();
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries().Where(e => e.State == EntityState.Modified))
        {
            if (entry.Metadata.FindProperty("UpdatedAt") != null)
                entry.Property("UpdatedAt").CurrentValue = now;
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
