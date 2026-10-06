using f26_pa1_lrballintine.Data;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<GolferStore>();

// Let the frontend (opened from a file or Live Server) call this API
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// Serve the frontend (index.html, Reasources/) from the folder above API/,
// so http://localhost:5050 opens the website
string frontendPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, ".."));
PhysicalFileProvider frontendFiles = new PhysicalFileProvider(frontendPath);

app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = frontendFiles });
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = frontendFiles,
    // Make the browser check for a newer index.js / style.css on every load,
    // so code changes show up without a hard refresh
    OnPrepareResponse = context =>
    {
        context.Context.Response.Headers.CacheControl = "no-cache";
    }
});

app.UseCors();
app.MapControllers();

app.Run("http://localhost:5050");
