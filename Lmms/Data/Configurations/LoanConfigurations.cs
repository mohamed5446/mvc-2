using Lmms.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Data.Configurations
{
    internal class LoanConfigurations : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.BorrowerName).IsRequired().HasMaxLength(100);
            builder.Property(b => b.ReturnDate).IsRequired(false);

            //1 book m loans
            builder.HasOne(b => b.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(b => b.BookId);

            //builder.HasData(
            //    new Loan
            //    {
                   
            //    },
            //    );

                
        }
    }
}
