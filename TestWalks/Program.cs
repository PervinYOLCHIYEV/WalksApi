using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.Win32;
using Serilog;
using TestWalks.Data;
using TestWalks.Mappings;
using TestWalks.Middlewares;
using TestWalks.Repositories;
using static Azure.Core.HttpHeader;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


//Adding Logger 
//ClearProviders() only tells ASP.NET Core to remove its default loggers.

builder.Logging.ClearProviders();

var logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/TestWalks_Log.txt", rollingInterval: RollingInterval.Day)  //what does this means ?? 
    .MinimumLevel.Warning()  //what type of levels do we have what are their differences ??
    .CreateLogger();


//what is this one ?

builder.Logging.AddSerilog(logger);




builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor(); // we need this one for accesing the image through the image url

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


//
builder.Services.AddSwaggerGen(options=>
{
    //This just creates:
    //API name
    //version
    //Swagger UI page
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    { 
        Title = "Test Walks API",
        Version = "v1" 
    });

    //  JWT Authorization setup for Swagger
    options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = JwtBearerDefaults.AuthenticationScheme
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {

        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = JwtBearerDefaults.AuthenticationScheme
                },
                Scheme = "Oauth2",
                Name=JwtBearerDefaults.AuthenticationScheme,
                In=ParameterLocation.Header
            },
            new List<string>()
        }
    });
});



builder.Services.AddDbContext<TestWalksDbContext>(options => 
options.UseSqlServer(builder.Configuration.GetConnectionString("TestWalksDbContextConnectionString")));
builder.Services.AddDbContext<TestWalksAuthDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("TestWalksAuthConnectionString")));

builder.Services.AddScoped<IWalkRepository, SQLWalkRepository>();
builder.Services.AddScoped<IRegionRepository, SQLRegionRepository>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<IImageRepository,LocalImageRepository>();

builder.Services.AddAutoMapper(typeof(AutoMapperProfiles));


//Before adding the authentication just add Identity solution
builder.Services.AddIdentityCore<IdentityUser>() //Add the core Identity system for managing users
.AddRoles<IdentityRole>()//Enable role management
.AddTokenProvider<DataProtectorTokenProvider<IdentityUser>>("TestWalks") // Register a system that generates secure tokens for users
.AddEntityFrameworkStores<TestWalksAuthDbContext>() //Store all Identity data in a database using Entity Framework Core
.AddDefaultTokenProviders();  //Register built-in token generators




////options for password 
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
    //    2.User settings(VERY COMMON)
    //options.User.RequireUniqueEmail = true;
    //    3.Lockout settings(SECURITY)
    //options.Lockout.MaxFailedAccessAttempts = 5;
    //    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    //4.Sign -in settings(VERY IMPORTANT)
    //  options.SignIn.RequireConfirmedEmail = true;
});


//Inject Authentication into services collection 
//AuthenticationScheme is needed for the Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = true, //Do you want to validate the issuer of the token ?
    ValidateAudience = true, //Do you want to validate the audience of the token ?
    ValidateLifetime = true, //Do you want to validate the expiration or not before values in the token ?  Check if token is expired
    ValidateIssuerSigningKey = true, //Check if token was SIGNED with my secret key
    ValidIssuer = builder.Configuration["Jwt:Issuer"],
    ValidAudience = builder.Configuration["Jwt:Audience"],
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
});




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionHandlerMiddleware>();  // what is the job of this?

app.UseHttpsRedirection();

//Add Autehntication into the middleware before the authoruization
//This will enable the authentication middleware in the request pipeline. It will look for the token in the incoming requests and validate it based on the configuration we provided earlier.
//If the token is valid, it will set the user context for the request, allowing us to access user information and roles in our controllers and actions.
app.UseAuthentication();
app.UseAuthorization();

//What is this one why we are using it ??
app.UseStaticFiles(new StaticFileOptions //why ?? 
{
    FileProvider= new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(),"Images")),
    RequestPath = "/Images"
    //https://localhost:1234/Images
});


app.MapControllers();

app.Run();