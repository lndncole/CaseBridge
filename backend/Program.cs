var builder = WebApplication.CreateBuilder(args);

// Configure the server.
builder.WebHost.UseUrls("http://localhost:5000");

// Register services.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Build the application.
var app = builder.Build();

// Configure the request pipeline.
app.MapOpenApi();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

// Start the server.
app.Run();