var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();
app.UseCors("Frontend");

app.MapGet("/api/hello", () => Results.Ok(new
{
    message = "Hello from ASP.NET Core"
}));

app.Run("http://localhost:5000");
