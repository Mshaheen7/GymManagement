using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Price)
                .HasPrecision(10, 2);

            builder.Property(p => p.IsActive)
    .HasDefaultValue(true)
    .HasSentinel(true);

            builder.Property(p => p.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t => t.HasCheckConstraint("CK_Plan_DurationDays", "[DurationDays] BETWEEN 1 AND 365"));

            builder.HasData(
                new Plan
                {
                    Id = 1,
                    Name = "Basic",
                    Description = "Basic monthly plan",
                    DurationDays = 30,
                    Price = 300m,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Plan
                {
                    Id = 2,
                    Name = "Standard",
                    Description = "Standard two-month plan",
                    DurationDays = 60,
                    Price = 500m,
                    IsActive = false,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Plan
                {
                    Id = 3,
                    Name = "Premium",
                    Description = "Premium three-month plan",
                    DurationDays = 90,
                    Price = 900m,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                },
                new Plan
                {
                    Id = 4,
                    Name = "Annual",
                    Description = "Annual plan",
                    DurationDays = 365,
                    Price = 3000m,
                    IsActive = true,
                    CreatedAt = new DateTime(2025, 1, 1)
                }
            );
        }
    }
}