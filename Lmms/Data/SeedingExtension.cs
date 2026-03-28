using Lmms.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lmms.Data
{
    public static class SeedingExtension
    {
        public static void Seed(this ModelBuilder builder)
        {
            builder.Entity<Author>().HasData(
                new Author { Name = "ali", AuthorId = 1 }
                );
            builder.Entity<Book>().HasData(
                new Book
                {
                    AuthorId = 1,
                    ISBN = "dasfa1",
                    Id = 1,
                    PublishYear = "2021-01-02",
                    CategoryId = 1,
                    Title = "tit;e",
                }
                );
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "horror", Description = "dfaf" }
                );
            builder.Entity<Loan>().HasData(
                new Loan { Id=1,BookId=1,LoanDate="2021-01-02",ReturnDate="2021-02-02",BorrowerName="ahmed"}
                );
        }
    }
}
