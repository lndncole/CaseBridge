using Microsoft.Data.Sqlite;
using Dapper;


var builder = WebApplication.CreateBuilder(args);

// Configure the server.
builder.WebHost.UseUrls("http://localhost:5050");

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

// Initialize the development database.
if (app.Environment.IsDevelopment())
{
    string databasePath = Path.Combine(
        app.Environment.ContentRootPath,
        "casebridge.db"
    );

    using var connection = new SqliteConnection(
        $"Data Source={databasePath}"
    );

    connection.Open();

    string schema = File.ReadAllText(
        Path.Combine(app.Environment.ContentRootPath, "Data", "schema.sql")
    );

    string seed = File.ReadAllText(
        Path.Combine(app.Environment.ContentRootPath, "Data", "seed.sql")
    );

    connection.Execute(schema);
    connection.Execute(seed);

    Console.WriteLine("Database initialized successfully.");
}

// Start the server.
app.Run();