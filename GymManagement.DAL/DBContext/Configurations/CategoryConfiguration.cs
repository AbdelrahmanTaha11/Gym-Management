using GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagement.DAL.DPContext.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Category> builder)
        {
            builder.Property(X => X.CategoryName)
                   .HasColumnType("varchar")
                     .HasMaxLength(20);
            builder.Property(X => X.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");



            // Seed data 
            builder.HasData(
                new Category { Id = 1, CategoryName = "Cardio" },
                new Category { Id = 2, CategoryName = "Strength" },
                new Category { Id = 3, CategoryName = "Boxing" },
                new Category { Id = 4, CategoryName = "Yoga" },
                new Category { Id = 5, CategoryName = "CrossFit" }
            );

        }
    }
}
