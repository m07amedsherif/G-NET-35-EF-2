using G_NET_35_EF_2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHubConsoleApp.Configurations
{
    public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            builder.ToTable("Attendees");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.FullName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(a => a.Email)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.HasIndex(a => a.Email)
                   .IsUnique();

            builder.OwnsOne(a => a.HomeAddress, address =>
            {
                address.Property(a => a.Street)
                       .IsRequired()
                       .HasMaxLength(250)
                       .HasColumnName("Street");

                address.Property(a => a.City)
                       .IsRequired()
                       .HasMaxLength(100)
                       .HasColumnName("City");

                address.Property(a => a.Country)
                       .IsRequired()
                       .HasMaxLength(100)
                       .HasColumnName("Country");

                address.Property(a => a.PostalCode)
                       .IsRequired()
                       .HasMaxLength(20)
                       .HasColumnName("PostalCode");
            });

            builder.HasOne(a => a.Badge)
                   .WithOne(b => b.Attendee)
                   .HasForeignKey<Badge>(b => b.AttendeeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}