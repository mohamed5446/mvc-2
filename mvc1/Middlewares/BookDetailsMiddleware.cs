using Cms.Data;
using Microsoft.EntityFrameworkCore;

namespace mvc1.Middlewares
{
    //public class BookDetailsMiddleware
    //{
    //    public RequestDelegate Next { get; set; }
    //    public BookDetailsMiddleware(RequestDelegate _next)
    //    {
    //        Next = _next;
    //    }
    //    public async Task InvokeAsync(HttpContext context)
    //    {
    //        Console.WriteLine(context.Request.QueryString);
    //        string isbn = context.Request.Query["ISBN"];
    //        AppDBContext dBContext = new AppDBContext();
    //        var book = dBContext.Books.Select(
    //            b => new
    //            {
    //                title = b.Title,
    //                authname = b.Author.Name,
    //                isbn = b.ISBN,
    //            }).FirstOrDefault(b => b.isbn == isbn);

    //        await context.Response.WriteAsync($"<p> {book.title} : {book.authname}$ </p>");
    //        await Next(context);
    //    }
    //}
}
