using MBDEVpro.API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


// Register SQLite DbContext
builder.Services.AddDbContext<MBDEVproAPIdbcontext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));


// Add Identity services
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    //options.Password.RequireDigit = true;
    //options.Password.RequireLowercase = true;
    //options.Password.RequireUppercase = true;
    //options.Password.RequireNonAlphanumeric = false;
    //options.Password.RequiredLength = 6;

    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false; 
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

}).AddEntityFrameworkStores<MBDEVproAPIdbcontext>().AddDefaultTokenProviders();


//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = "Identity.Application";
//    options.DefaultChallengeScheme = "Identity.Application";
//}).AddCookie("Identity.Application", options =>
//{
//    options.LoginPath = "/Account/Login"; // Set your login path
//    options.LogoutPath = "/Account/Logout"; // Set your logout path
//    options.AccessDeniedPath = "/Account/AccessDenied"; // Set your access denied path
//});


// Add JWT authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

})
    .AddJwtBearer( options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            //ValidateIssuer = true,
            //ValidateAudience = true,
            //ValidateLifetime = true,
            //ValidateIssuerSigningKey = true,
            //ValidIssuer = builder.Configuration["Jwt:Issuer"],
            //ValidAudience = builder.Configuration["Jwt:Audience"],
            //IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))

            ValidateIssuer = true,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            //IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
});


// Add authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
    options.AddPolicy("UserPolicy", policy => policy.RequireRole("User"));
});



// Register the Swagger generator; custom details
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "MBDEVpro_JWT_RoleBasedAuthIdentity v1 | .NET CORE 11",
        Description = "manages business customers",
        TermsOfService = new Uri("https://images3.alphacoders.com/967/thumb-1920-96797.jpg"),
        Contact = new OpenApiContact
        {
            Name = "MBDEVpro_JWT_RoleBasedAuthIdentityAdministrator@encom.com",
            Url = new Uri("https://m.media-amazon.com/images/I/71rVfyrUzPL._SL1101_.jpg"),
        },
        License = new OpenApiLicense
        {
            Name = "No license",
            Url = new Uri("https://example.com/license"),
        }
    });
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    //https://localhost:7143/scalar
    //https://localhost:7143/scalar/#description/introduction 

    //Log.Information("MBDEVpro_JWT_RoleBasedAuthIdentity: (Development Environment)");
    app.UseDeveloperExceptionPage();
}


if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Test")
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        //c.SwaggerEndpoint("/MBDEVpro_JWT_RoleBasedAuthIdentity/swagger/v1/swagger.json", "MBDEVpro_JWT_RoleBasedAuthIdentity v1 .NET CORE 11");
        c.SwaggerEndpoint("../swagger/v1/swagger.json", "MBDEVpro_JWT_RoleBasedAuthIdentity v1 .NET CORE 11");
        //c.SwaggerEndpoint("/swagger/index.html", "MBDEVpro_JWT_RoleBasedAuthIdentity v1 .NET CORE 11");
        // applicationUrl": "https://localhost:7143;http://localhost:5095"
        //  Swagger UI This app:
        //  (HTTP) 
        //•	HTTP Access: https://localhost:7143/swagger/index.html
        //•	Swagger JSON: https://localhost:7143/swagger/v1/swagger.json
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
