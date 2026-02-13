var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Allow React dev server to call the API
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // Vite's default port
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("DevCors");
app.MapControllers();

app.Run();