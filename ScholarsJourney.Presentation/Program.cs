using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ScholarsJourney.Business;
using ScholarsJourney.Data;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// For sessions
builder.Services.AddSession(); // Session services

builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

// Database and User Services
builder.Services.AddDbContext<ApplicationDbContext>();
builder.Services.AddScoped<IPasswordHasherService, PasswordHasherService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISubjectUserService, UserService>();
builder.Services.AddScoped<IAuthenticationUserService, UserService>();

// Subject Services and Repos
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<ISessionSubjectService, SubjectService>();

// Milestone Services and Repos
builder.Services.AddScoped<IMilestoneService, MilestoneService>();
builder.Services.AddScoped<IMilestoneRepository, MilestoneRepository>();
builder.Services.AddScoped<ISubjectMilestoneService, MilestoneService>();

// Session Services and Repos
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();

// Other Services
builder.Services.AddScoped<IJwtService, JwtService>();

// Logging to file
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console() // Logs to console
    .WriteTo.File("Logs/errors.log", rollingInterval: RollingInterval.Day) // Logs to a file
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog();

// Configure JWT authentication
builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = builder.Environment.IsDevelopment() ? false : true; // Adjust for prod
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"], // Accessing Configuration via builder.Configuration
            ValidAudience = builder.Configuration["Jwt:Audience"], // Accessing Configuration via builder.Configuration
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!) // Accessing Configuration via builder.Configuration
            ),
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();

// Authentication and Authorization middleware
app.UseAuthentication(); // Ensure authentication middleware is first
app.UseAuthorization(); // Authorization middleware

app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

// Add middleware for exception handling
app.UseMiddleware<ExceptionMiddleware>();

app.Run();
