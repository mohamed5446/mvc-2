using Cms.Data.Configurations;
using Lmms.Data;
using Lmms.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Eventing.Reader;

namespace Cms.Data
{
    public class AppDBContext:IdentityDbContext<ApplicationUser>
    {
        //protected override void OnConfiguring(DbContextOptionsBuilder builder)
        //{
        //    builder.UseSqlServer("Server=.;Database=newlib;Integrated Security=True;TrustServerCertificate=True;");
        //    base.OnConfiguring(builder);
        //}
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfiguration(new BookConfigurations());
            builder.ApplyConfiguration(new AuthorConfigurations());
            builder.ApplyConfiguration(new LoanConfigurations());
            builder.ApplyConfiguration(new CategoryConfigurations());
            builder.Seed();

            //builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            //SeedRoles(builder);
            base.OnModelCreating(builder);

        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Loan> Loans {  get; set; }
        public DbSet<BookAttachment> Attachments {  get; set; }

    }
}
