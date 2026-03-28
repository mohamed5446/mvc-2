using Cms.Data;
using System.Text;

namespace mvc1.Middlewares
{
    public class BookListMiddleware
    {
        //    public RequestDelegate Next { get; set; }
        //    public BookListMiddleware(RequestDelegate _next)
        //    {
        //        Next = _next;
        //    }
        //    public async Task InvokeAsync(HttpContext context)
        //    {
        //        if (context.Request.Path == "/books")
        //        {
        //            AppDBContext dBContext = new AppDBContext();
        //            var list = dBContext.Books.Select(
        //                b => new
        //                {
        //                    title = b.Title,
        //                    authName = b.Author.Name
        //                });
        //            StringBuilder str = new StringBuilder();

        //            foreach (var book in list)
        //            {
        //                str.Append($"<p> title :{book.title} /n author : {book.authName} </p>");
        //            }

        //            await context.Response.WriteAsync(str.ToString());
        //        }
        //            await Next(context);
        //    }
    }
}
