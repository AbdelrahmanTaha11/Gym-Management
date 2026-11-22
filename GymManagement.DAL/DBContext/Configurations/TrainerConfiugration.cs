using GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.DPContext.Configurations
{
    public class TrainerConfiugration : GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {

        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(X => X.CreatedAt)
                    .HasColumnName("HireDate")
                    .HasDefaultValueSql("GETDATE()");
            base.Configure(builder); // Apply the base configuration for GymUser(Parent)
        }
    }
}
