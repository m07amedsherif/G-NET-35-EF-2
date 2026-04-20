using EventHubConsoleApp.Configurations;
using G_NET_35_EF_2.Entities;
using G_NET_35_EF_2.Entities.EventHubConsoleApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventHubConsoleApp
{
    public class AppDbContext : DbContext
    {
        public DbSet<Organizer> Organizers => Set<Organizer>();
        public DbSet<OrganizerProfile> OrganizerProfiles => Set<OrganizerProfile>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Attendee> Attendees => Set<Attendee>();
        public DbSet<Badge> Badges => Set<Badge>();
        public DbSet<Registration> Registrations => Set<Registration>();

        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new OrganizerProfileConfiguration());
            modelBuilder.ApplyConfiguration(new AttendeeConfiguration());
            modelBuilder.ApplyConfiguration(new RegistrationConfiguration());

            modelBuilder.Entity<Event>(entity =>
            {
                entity.ToTable("Events");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.Description)
                      .IsRequired()
                      .HasMaxLength(4000);

                entity.Property(e => e.StartDate)
                      .IsRequired();

                entity.Property(e => e.EndDate)
                      .IsRequired(false);

                entity.Property(e => e.MaxAttendees)
                      .IsRequired();

                entity.HasCheckConstraint("CK_Events_MaxAttendees", "[MaxAttendees] > 0");

                entity.HasCheckConstraint(
                    "CK_Events_EndDate",
                    "[EndDate] IS NULL OR [EndDate] >= [StartDate]");

                entity.HasOne(e => e.Organizer)
                      .WithMany(o => o.Events)
                      .HasForeignKey(e => e.OrganizerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ParentEvent)
                      .WithMany(e => e.Sessions)
                      .HasForeignKey(e => e.ParentEventId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property<DateTime>("CreatedAt")
                      .HasDefaultValueSql("GETDATE()");

                entity.Property<DateTime>("LastModified")
                      .HasDefaultValueSql("GETDATE()");
            });

            modelBuilder.Entity<Badge>()
                        .HasIndex(b => b.BadgeNumber)
                        .IsUnique();

            modelBuilder.Entity<Badge>()
                        .HasIndex(b => b.AttendeeId)
                        .IsUnique();

            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges()
        {
            UpdateLastModified();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateLastModified();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateLastModified()
        {
            var eventEntries = ChangeTracker.Entries<Event>();

            foreach (var entry in eventEntries)
            {
                if (entry.State == EntityState.Modified)
                {
                    entry.Property("LastModified").CurrentValue = DateTime.Now;
                }
            }
        }
    }
}