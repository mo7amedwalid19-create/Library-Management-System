using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library_management_System.Configrations
{
    internal class BookConfigration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => x.ISBN)
                .IsUnique();
            builder.Property(x => x.ISBN).
                IsRequired();

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);
            //builder.Property(x => x.Author)
            //    .IsRequired();
            //builder.Property(x=>x.TotalCopies)
            //    .IsRequired();
            //builder.Property(x=>x.AvailableCopies)
            //    .IsRequired();


        builder.Property(b => b.PublicationYear)
               .IsRequired();
            builder.HasMany(b => b.borrowingTransactions)
              .WithOne(b => b.Book)
              .HasForeignKey(b => b.BookId);

         

        }
    }
}
