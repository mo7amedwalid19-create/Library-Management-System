using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_management_System.Configrations
{
    internal class BorrowingTransactionsConfigrations : IEntityTypeConfiguration<BorrowingTransaction>
    {
        public void Configure(EntityTypeBuilder<BorrowingTransaction> builder)
        {
             
            builder.HasKey(t => t.Id);
            builder.HasOne(t => t.Member)
                .WithMany(m => m.borrowingTransactions)
                .HasForeignKey(t => t.MemberId)
                .OnDelete(DeleteBehavior.Restrict); 
            builder.HasOne(t => t.Book)
               .WithMany(m => m.borrowingTransactions)
               .HasForeignKey(t => t.BookId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.Property(t => t.Dateborrow)
                .IsRequired();

            builder.Property(x => x.Late_fees)
                .HasPrecision(18, 2);


        }
    }
}
