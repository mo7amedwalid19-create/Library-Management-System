using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library_management_System.Configrations
{
  

    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            // 1. إعدادات الجدول
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(50);

            // 2. زرع البيانات (Data Seeding) 
            // نقلناهم هنا بدل الـ DbContext عشان يبقى "Clean Code"
            builder.HasData(
                new Category { Id = 1, Name = "Fiction" },
                new Category { Id = 2, Name = "Non-Fiction" },
                new Category { Id = 3, Name = "Science" },
                new Category { Id = 4, Name = "History" },
                new Category { Id = 5, Name = "Technology" }
            );
        }
    }
}
