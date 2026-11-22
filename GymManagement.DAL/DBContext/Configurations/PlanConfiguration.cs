using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project_MVC__GYM_.Models;

namespace Project_MVC__GYM_.DPContext.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Name)
                   .HasMaxLength(100)
                   .HasColumnType("varchar");

            builder.Property(p => p.Description)
                    .HasMaxLength(200);

            builder.Property(P=>P.Price)
                        .HasPrecision(10, 2);

            builder.Property(p=>p.CreatedAt)
                        .HasDefaultValueSql("GETDATE()");

            builder.ToTable(Tp =>
            {

                Tp.HasCheckConstraint("PlanDuration", "Duration BETWEEN 1 AND 365");
            });








        }
    
    }
}
