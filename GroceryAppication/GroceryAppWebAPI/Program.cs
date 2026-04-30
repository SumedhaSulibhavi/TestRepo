//using GroceryApp.DAL;
//using GroceryApp.Service;
//using GroceryAppWebAPI.Helpers;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi;
////using Microsoft.OpenApi.Models;
//using System.Security.Claims;
//using System.Text;

//var builder = WebApplication.CreateBuilder(args);

//// Add services
//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();

//// ✅ Swagger with JWT (simple version)

//builder.Services.AddSwaggerGen(options =>
//{
//    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    {
//        Description = "Enter token like: Bearer {your token}",
//        Name = "Authorization",
//        In = ParameterLocation.Header,
//        Type = SecuritySchemeType.Http,
//        Scheme = "bearer"
//    });

//    options.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        {
//            new OpenApiSecurityScheme
//            {
//                Reference = new OpenApiReference
//                {
//                    Type = ReferenceType.SecurityScheme,
//                    Id = "Bearer"
//                }
//            },
//            new List<string>()
//        }
//    });
//});

//// DbContext
//builder.Services.AddDbContext<GroceryApplicationContext>();

//// Services
//builder.Services.AddScoped<GroceryService>();
//builder.Services.AddScoped<JwtService>();

//// JWT Authentication
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,
//            ValidIssuer = builder.Configuration["Jwt:Issuer"],
//            ValidAudience = builder.Configuration["Jwt:Audience"],
//            IssuerSigningKey = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
//            ),
//            RoleClaimType = "role"
//        };
//    });

//var app = builder.Build();

//// Swagger
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//// Middleware
//app.UseHttpsRedirection();

//app.UseAuthentication();  
//app.UseAuthorization();

//app.MapControllers();

//app.Run();

using GroceryApp.DAL;
using GroceryApp.Service;
using GroceryAppWebAPI.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    });

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
    // Define the API Key security scheme
    c.AddSecurityDefinition("apiKey", new OpenApiSecurityScheme
    {
        Description = "Enter your API Key to unlock the endpoints.",
        Name = "apikey",             // The name of the header or query parameter
        In = ParameterLocation.Header, // We'll put ours in the Header
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });




    //1.You MUST define HOW the Bearer token works
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter your token only.",
        Name = "Authorization",           // The header name
        In = ParameterLocation.Header,    // Where it lives
        Type = SecuritySchemeType.Http,   // This makes Swagger handle the "Bearer " prefix for you
        Scheme = "bearer",                // Must be lowercase "bearer"
        BearerFormat = "JWT"
    });

    // Wrap the requirement in a lambda function: doc => new ...
    c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
{
    {
        new OpenApiSecuritySchemeReference("Bearer"),
        new List<string>()
    },
    {
        new OpenApiSecuritySchemeReference("apiKey"),
        new List<string>()
    }
});

    //// FIX: Add the lambda 'doc =>' before the requirement
    //c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    //{
    //    {
    //        // Use the new reference class pointing to your definition ID
    //        new OpenApiSecuritySchemeReference("Bearer"),
    //        new List<string>()
    //    },
    //    { new OpenApiSecuritySchemeReference("apiKey"), new List<string>() }
    //});

});

builder.Services.AddDbContext<GroceryApplicationContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<GroceryService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

//builder.Services.AddControllers(options =>
//{
//    // This blocks EVERYTHING, including Swagger UI
//    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
//    options.Filters.Add(new AuthorizeFilter(policy));
//});

//builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("SwaggerCorsPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5243") // Replace with your actual Swagger UI origin
              .AllowAnyMethod()
              .WithHeaders("Content-Type", "api_key", "Authorization"); // Allow your custom headers
    });
});

var app = builder.Build();

app.UseStaticFiles();
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/swagger"))
    {
        await next();
        return;
    }
    await next();
});
app.UseRouting();
app.UseCors("SwaggerCorsPolicy");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
           c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1")
        );
    //app.UseMiddleware<SwaggerKeyMiddleware>();

}
//app.MapOpenApi();

app.MapSwagger().AllowAnonymous();

//app.Use((context, next) =>
//{
//    if (context.Request.Path.StartsWithSegments("/swagger"))
//    {
//        // Use Set instead of trying to assign to Get()
//        context.Features.Set<IAllowAnonymous>(new AllowAnonymousAttribute());
//    }
//    return next();
//});


//app.UseHttpsRedirection();
app.MapGroup("/swagger").AllowAnonymous();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
