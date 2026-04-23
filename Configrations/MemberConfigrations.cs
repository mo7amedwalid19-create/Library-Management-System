using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library_management_System.Configrations
{
    internal class MemberConfigrations : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
             
            builder.HasKey(x => x.Id);
            builder.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(50); ;
            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(50); ;
            builder.Property(x => x.Email)
                .IsRequired().HasMaxLength(150); ;
            builder.HasIndex(x => x.Email)
                .IsUnique();
           
            builder.Property(x => x .MembershipDate)
              .IsRequired();
            builder.HasMany(b => b.borrowingTransactions)
                .WithOne(b => b.Member)
                .HasForeignKey(b=>b.MemberId);




        }
    }
}
