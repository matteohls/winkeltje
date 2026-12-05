using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async context =>
{
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync(@"
        <html>
        <head><title>Home - My C# Website</title></head>
        <body>
            <h1>Welcome to My C# Website!</h1>
            <p>This is a minimal ASP.NET Core web app.</p>
            <a href=""/about"">About</a>
        </body>
        </html>
    ");
});

app.MapGet("/about", async context =>
{
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync(@"
        <html>
        <head><title>About - My C# Website</title></head>
        <body>
            <h1>About This Site</h1>
            <p>This site is built with ASP.NET Core and C# 12, running on .NET 8.</p>
            <a href=""/"">Home</a>
        </body>
        </html>
    ");
});

app.Run();