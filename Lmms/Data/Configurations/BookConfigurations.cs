using Lmms.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Data.Configurations
{
    public class BookConfigurations : IEntityTypeConfiguration<Book>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Book> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b=>b.Title).IsRequired().HasMaxLength(200);

            //1 author m books
            builder.HasOne(b => b.Author)
                 .WithMany(i => i.Books)
                 .HasForeignKey(b => b.AuthorId);

            //1 category m books
            builder.HasOne(b => b.Category)
                .WithMany(d => d.Books)
                .HasForeignKey(b => b.CategoryId);

            builder.HasMany(p => p.Attachments)
                .WithOne(a => a.Book)
                .HasForeignKey(a => a.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            ////1 book m loans
            //builder.HasMany(b => b.loa)
            //    .WithOne(e => e.Course)
            //    .HasForeignKey(b => b.CourseId);



        }
    }
}
