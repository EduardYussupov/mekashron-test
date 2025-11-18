var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

// Endpoint /login
app.MapPost("/login", (LoginRequest req) =>
{
    if (req.username == "User" && req.password == "Password")
        return Results.Ok(new { success = true });

    return Results.BadRequest(new { success = false });
});

app.Run();

public record LoginRequest(string username, string password);