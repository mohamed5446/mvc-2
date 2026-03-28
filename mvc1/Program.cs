using Cms.Data;
using Lmms.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using mvc1.Middlewares;
using Repository.Repos;

namespace mvc1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<AppDBContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
               .AddEntityFrameworkStores<AppDBContext>();
            builder.Services.AddScoped<UserRepository>();
            builder.Services.AddScoped<BookRepository>();
            builder.Services.AddScoped<AuthorRepository>();
            builder.Services.AddScoped<CategoryRepository>();
            builder.Services.AddScoped<AttachmentsRepository>();
            var app = builder.Build();

            //// Configure the HTTP request pipeline.
            //if (!app.Environment.IsDevelopment())
            //{
            //    app.UseExceptionHandler("/Home/Error");
            //    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            //    app.UseHsts();
            //}

            app.UseHttpsRedirection();
            //app.UseMiddleware<RequestLogMiddleware>();
            //app.UseMiddleware<BookListMiddleware>();
            //app.UseMiddleware<BookDetailsMiddleware>();
           app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthorization(); 

            //app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            //app.Run(async context =>
            //{
            //    context.Response.StatusCode = 404; 
            //    context.Response.ContentType = "text/html"; 

            //    await context.Response.WriteAsync("<html><body><h1>Resource Not Found</h1></body></html>");
            //});
            app.Run();
        }
    }
}
