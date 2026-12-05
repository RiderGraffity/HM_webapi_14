using System.Text;
using HM_webapi_7.Midleware;
using HM_webapi_7.Model; 
using HM_webapi_7.ServicesInterfaces.Db;
using HM_webapi_7.ServicesInterfaces.Auth;
using HM_webapi_7.ServicesInterfaces.Token;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using HM_webapi_7.ServicesInterfaces.ProductImages;
namespace HM_webapi_7
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(x => x.Value != null && x.Value.Errors.Count > 0)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

                    return new BadRequestObjectResult(new
                    {
                        Status = 400,
                        message = "Validation failed",
                        errors
                    });
                };
            });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddAutoMapper(cfg => { }, typeof(ProductProfile));

            builder.Services.AddDbContext<ProductsDbContext>(options =>
    options.UseNpgsql(
        "Host=localhost;Port=5432;Database=Shop;Username=postgres;Password=1111"
    ));
            builder.Services.AddScoped<IDbServis, DbServis>();
            builder.Services.AddScoped<IProductImages, ProductImagesServis>();
            builder.Services.AddScoped<IAuthServis, AuthServis>();
            builder.Services.AddScoped<ITokenServis, TokenServis>();

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
                    };
                });
            builder.Services.AddAuthorization();

            var app = builder.Build();
            
            app.UseMiddleware<CheckRequestOnExeptionsMidleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
