using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

// usual service config
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin() // allow all domains
            .AllowAnyMethod() // GET, POST, PUT, DELETE, etc.
            .AllowAnyHeader(); // allow custom headers
    });
});

var app = builder.Build();

// 🔥 Run database initializer at app start
InitializeDatabase();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();
return;


// ================================================
// 🔹 DB Initialization helper
// ================================================
void InitializeDatabase()
{
    const string connectionString = "Data Source=vulndb.sqlite";

    using var conn = new SqliteConnection(connectionString);
    conn.Open();

    using var cmd = conn.CreateCommand();

    cmd.CommandText =
        """
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL,
                Password TEXT NOT NULL,
                ISAdmin INTEGER DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS Books (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT,
                Author TEXT,
                PRICE INTEGER
            );
        """;
    cmd.ExecuteNonQuery();

    // Seed admin if not exists (optional)
    cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username='admin'";
    var count = Convert.ToInt32(cmd.ExecuteScalar());

    if (count == 0)
    {
        cmd.CommandText = "INSERT INTO Users (Username, Password, IsAdmin) VALUES ('admin','admin123', 1)";
        cmd.ExecuteNonQuery();
    }

    conn.Close();
}