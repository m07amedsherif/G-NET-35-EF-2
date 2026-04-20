using G_NET_35_EF_2.Entities.EventHubConsoleApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHubConsoleApp.Configurations
{
    public class RegistrationConfiguration : IEntityTypeConfiguration<Registration>
    {
        public void Configure(EntityTypeBuilder<Registration> builder)
        {
            builder.ToTable("Registrations");

            builder.HasKey(r => new { r.AttendeeId, r.EventId });

            builder.Property(r => r.NoteToOrganizer)
                   .HasMaxLength(500);

            builder.Property(r => r.RegisteredAt)
                   .HasDefaultValueSql("GETDATE()");

            builder.HasOne(r => r.Attendee)
                   .WithMany(a => a.Registrations)
                   .HasForeignKey(r => r.AttendeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Event)
                   .WithMany(e => e.Registrations)
                   .HasForeignKey(r => r.EventId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}