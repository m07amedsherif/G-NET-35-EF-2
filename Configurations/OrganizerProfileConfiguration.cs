using G_NET_35_EF_2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHubConsoleApp.Configurations
{
    public class OrganizerProfileConfiguration : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {
            builder.ToTable("OrganizerProfiles");

            builder.HasKey(op => op.OrganizerId);

            builder.Property(op => op.Biography)
                   .HasMaxLength(1000);

            builder.Property(op => op.WebsiteUrl)
                   .HasMaxLength(500);

            builder.Property(op => op.LogoPath)
                   .HasMaxLength(500);

            builder.HasOne(op => op.Organizer)
                   .WithOne(o => o.Profile)
                   .HasForeignKey<OrganizerProfile>(op => op.OrganizerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}