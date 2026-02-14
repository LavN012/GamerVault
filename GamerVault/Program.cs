using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using GamerVault.Data;
using Microsoft.AspNetCore.Rewrite;
using GamerVault.Models;
using GamerVault.Utilities;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Configure session storage
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add HttpContextAccessor (needed for CartHelper + session access)
builder.Services.AddHttpContextAccessor();

// Register dependencies
builder.Services.AddScoped<CartHelper>();

// Add Razor Pages
builder.Services.AddRazorPages();

// Register Database Context
builder.Services.AddDbContext<GamerVaultDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    sqlOptions => sqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null))
);

// Add Authentication Service (Cookie-based)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";          // Redirect here if not logged in
        options.LogoutPath = "/Logout";        // Logout page
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Cookie expiry
        options.SlidingExpiration = true;      // Refresh cookie on activity
    });

var app = builder.Build();

// Check DB connection
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<GamerVaultDbContext>();
    try
    {
        dbContext.Database.OpenConnection();
        dbContext.Database.CloseConnection();
        Console.WriteLine("Database Connection Successful!");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Database Connection Failed: " + ex.Message);
    }
}

// Configure Middleware (ORDER MATTERS)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();             // Keep session (e.g. for CartHelper)

app.UseAuthentication();      // REQUIRED for cookie login to work
app.UseAuthorization();

app.MapRazorPages();
app.Run();
