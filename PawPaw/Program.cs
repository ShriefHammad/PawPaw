using BLL.DependencyInjection;
using Core.Settings;
using DAL.DependencyInjection;
using DAL.Data;
using DAL.Data.Seeding;
using DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

namespace PawPaw
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Settings Configuration
            builder.Services.Configure<Jwt_Settings>(
                builder.Configuration.GetSection(Jwt_Settings.Section_Name));
            builder.Services.Configure<Admin_Settings>(
                builder.Configuration.GetSection(Admin_Settings.Section_Name));

            // 2. JWT & Connection String Retrieval
            var jwt_Settings = builder.Configuration
                .GetSection(Jwt_Settings.Section_Name)
                .Get<Jwt_Settings>()
                ?? throw new InvalidOperationException("JWT settings are missing in configuration.");

            var connection_String = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Default connection string is missing.");

            // 3. Database & Identity
            builder.Services.AddDbContext<PawPawDbContext>(options =>
                options.UseSqlServer(connection_String));

            builder.Services
                .AddIdentity<User, IdentityRole>(options =>
                {
                    options.Password.RequiredLength = 6;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.User.RequireUniqueEmail = true;
                })
                .AddEntityFrameworkStores<PawPawDbContext>()
                .AddDefaultTokenProviders();

            // 4. Authentication & JWT Bearer
            builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.SaveToken = true;
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwt_Settings.Issuer,
                        ValidAudience = jwt_Settings.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwt_Settings.Secret_Key)),
                        ClockSkew = TimeSpan.Zero
                    };
                });

            builder.Services.AddAuthorization();

            // 5. CORS (Critical for Flutter communication)
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // 6. Custom Project Services (BLL, DAL, Seeding)
            builder.Services.Add_BLL_Services();
            builder.Services.Add_DAL_Services();
            builder.Services.AddScoped<IData_Seeder, Data_Seeder>();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // 7. Swagger Generation Configuration
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "PawPaw API",
                    Version = "v1",
                    Description = "PawPaw multi-feature API (Doctors, Social, Marketplace)."
                });

                var jwt_Scheme = new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Enter: Bearer {your JWT token}",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference
                    {
                        Id = JwtBearerDefaults.AuthenticationScheme,
                        Type = ReferenceType.SecurityScheme
                    }
                };

                options.AddSecurityDefinition(jwt_Scheme.Reference.Id, jwt_Scheme);
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    { jwt_Scheme, Array.Empty<string>() }
                });
            });

            var app = builder.Build();

            // 8. Auto-Seed Database
            using (var scope = app.Services.CreateScope())
            {
                var seeder = scope.ServiceProvider.GetRequiredService<IData_Seeder>();
                await seeder.Seed_Async();
            }

            // 9. Middleware Pipeline (Order Matters!)

            // Swagger enabled for Production (MonsterASP)
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                // Using relative path "./v1/swagger.json" for better IIS compatibility
                options.SwaggerEndpoint("./v1/swagger.json", "PawPaw API v1");
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Apply CORS before Authentication
            app.UseCors("AllowAll");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}