using GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.DPContext.Configurations
{
    public class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<MemberShip> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(X => X.CreatedAt)
                    .HasColumnName("StartDate")
                    .HasDefaultValueSql("Getdate()");

        }
    }
}
