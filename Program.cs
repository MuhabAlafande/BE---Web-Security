using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using University_Library_Portal;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity Core
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
});

// Add Controllers
builder.Services.AddControllers();

// CORS (Allow Angular)
builder.Services.AddCors(o => o.AddPolicy("AllowAll",
    b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()
));

var app = builder.Build();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var user = await userManager.FindByNameAsync("admin");
    if (user == null)
    {
        user = new IdentityUser
        {
            UserName = "admin",
            Email = "admin@site.com",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(user, "admin123"); // This hashes password correctly
    }
}

app.Run();