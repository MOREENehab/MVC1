using System.Diagnostics;

namespace MVC1.middleware
{
    public class requesttimingmiddleware
    {
        private readonly RequestDelegate _next;

        public requesttimingmiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task Invoke(HttpContext context) { 
            var watch= Stopwatch.StartNew();
            await _next(context);
            watch.Stop();
            Console.WriteLine($"{context.Request.Path},{watch.ElapsedMilliseconds}ms");
        }
    }
}
