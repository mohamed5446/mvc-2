namespace mvc1.Middlewares
{
    public class RequestLogMiddleware
    {
        public RequestDelegate Next { get; set; }
        public RequestLogMiddleware(RequestDelegate request)
        {
            Next = request;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            //localhost:5004/productDetails?id=2
            var path = context.Request.Path;
            Console.WriteLine(path);
            ///
            await Next(context);

        }
    }
}
