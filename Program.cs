using Fermy_BackEnd.Helpers;
using Fermy_BackEnd.Middleware;
using Fermy_BackEnd.Models;
using Fermy_BackEnd.Models.Data;
using Fermy_BackEnd.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Globalization;
using System.Text;

namespace Fermy_BackEnd
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Port
            var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
            builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

            // DbContext
            builder.Services.AddDbContext<DbEntity>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("cs")));

            // Memory cache
            builder.Services.AddMemoryCache();

            // JWT Authentication
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ClockSkew = TimeSpan.Zero
                    };
                });

            // Permission Middleware Options
            builder.Services.AddPermissionAuthorization(options =>
            {
                options.CacheDuration = TimeSpan.FromMinutes(10);
                options.EnableUsageLogging = true;
            });

            // Email settings
            builder.Services.Configure<EmailSettings>(
                builder.Configuration.GetSection("SendGrid"));

            builder.Services.AddScoped<GenerateToken>();
            builder.Services.AddScoped<Email>();
            builder.Services.AddScoped<GenerateIdentificationNumber>();

            // Localization
            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
            builder.Services.AddControllers()
                .AddDataAnnotationsLocalization()
                .AddViewLocalization();

            // Authorization
            builder.Services.AddAuthorization();

            // HttpClient & Hosted services
            builder.Services.AddHttpClient();
            builder.Services.AddHostedService<CleanupExpiredTokensService>();

            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // Swagger/OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Fermy_BackEnd API",
                    Version = "v1"
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] + token"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });

                c.CustomSchemaIds(type => type.FullName);
            });

            // BUILD APP NOW
            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DbEntity>();
                db.Database.Migrate();
                PermissionSeeder.SeedPermissions(db);
            }

            // Swagger
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseCors("AllowAll");
            app.UseHttpsRedirection();

            // Auth pipeline
            app.UseAuthentication();
            app.UsePermissionAuthorizationMiddleware();
            app.UseAuthorization();

            // Localization
            var supportedCultures = new[]
            {
                new CultureInfo("en"),
                new CultureInfo("ar")
            };

            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures
            });

            // Map controllers
            app.MapControllers();

            app.Run();
        }
    }
}
