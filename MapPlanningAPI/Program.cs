using System.Text;
using MapPlanningAPI.Data;
using MapPlanningAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new NetTopologySuite.IO.Converters.GeoJsonConverterFactory());
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Database Configuration
var connectionStringApp = builder.Configuration.GetConnectionString("AppDbConnection");
var connectionStringLegacy = builder.Configuration.GetConnectionString("LegacyDbConnection");

// AppDbContext (Read/Write)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionStringApp, o => o.UseNetTopologySuite()));

// LegacyDbContext (Read-Only)
builder.Services.AddDbContext<LegacyDbContext>(options =>
    options.UseNpgsql(connectionStringLegacy, o => o.UseNetTopologySuite()));

// 2. Auth Configuration
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IParcelService, ParcelService>();
builder.Services.AddScoped<IFeeCalculationService, FeeCalculationService>();

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication(); // Enable Auth
app.UseAuthorization();

app.MapControllers();

app.Run();
