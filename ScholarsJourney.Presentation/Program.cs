using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.DependencyInjection;
using ScholarsJourney.Business;
using ScholarsJourney.Data;

var builder = WebApplication.CreateBuilder(args);

// For HTTPS redirection, set the HTTPS port explicitly (e.g., 443):
/* builder.Services.Configure<HttpsRedirectionOptions>(options => */
/* { */
/*     options.HttpsPort = 443;  // default HTTPS port for production */
/* }); */

// Add services to the container.
builder.Services.AddControllersWithViews();

// For sessions
builder.Services.AddSession();

builder.Services.AddDbContext<ApplicationDbContext>();

// Register PasswordHasher as the implementation for IPasswordHasher
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();

// Register AuthenticationService
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

// Register IUserRepository with its concrete implementation (UserRepository)
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Other services like repositories, etc.
var app = builder.Build();

// For sessions
app.UseSession();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();
