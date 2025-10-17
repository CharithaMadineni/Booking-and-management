using EventManagement.Data;

using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authentication.JwtBearer;

using Microsoft.IdentityModel.Tokens;

using Microsoft.OpenApi.Models;

using System.Text;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// ----- EF Core - LocalDB -----

builder.Services.AddDbContext<AppDbContext>(options =>

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ----- Add Controllers -----

builder.Services.AddControllers()

    .AddJsonOptions(opts =>

    {

        // Keeps property names as defined in C# (no camelCase)

        opts.JsonSerializerOptions.PropertyNamingPolicy = null;

    });

// ----- Swagger -----

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>

{

    options.SwaggerDoc("v1", new() { Title = "Event Management API", Version = "v1" });

    // ?? Enable JWT Bearer token input in Swagger UI

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme

    {

        Name = "Authorization",

        Type = SecuritySchemeType.ApiKey,

        Scheme = "Bearer",

        BearerFormat = "JWT",

        In = ParameterLocation.Header,

        Description = "Enter your JWT token here. Example: **Bearer eyJhbGciOiJIUzI1NiIsInR...**"

    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement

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

            new string[] {}

        }

    });

});

// ----- CORS Policy -----

builder.Services.AddCors(options =>

{

    options.AddPolicy("AllowAngularDev",

        policy => policy

            .WithOrigins("http://localhost:4200") // Angular frontend URL

            .AllowAnyHeader()

            .AllowAnyMethod()

            .AllowCredentials());

});

// ----- JWT Authentication -----

var jwtKey = builder.Configuration["Jwt:Key"];     // from appsettings.json or secrets.json

var jwtIssuer = builder.Configuration["Jwt:Issuer"];

var jwtAudience = builder.Configuration["Jwt:Audience"]; // optional if you want to validate audience

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

    .AddJwtBearer(options =>

    {
        var jwt = builder.Configuration.GetSection("Jwt");
        options.TokenValidationParameters = new TokenValidationParameters

        {

            ValidateIssuer = true,

            ValidateAudience = true, // change to false if you don’t care about audience

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,

            ValidIssuer = jwt["Issuer"],

            ValidAudience = jwt["Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            RoleClaimType=ClaimTypes.Role,
            NameClaimType=ClaimTypes.Email

        };

    });

var app = builder.Build();

// ----- Auto-migrate DB on startup (dev only) -----

using (var scope = app.Services.CreateScope())

{

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.Migrate();

}

// ----- Middleware -----

if (app.Environment.IsDevelopment())

{

    app.UseSwagger();

    app.UseSwaggerUI();

}

app.UseRouting();

// Enable CORS

app.UseCors("AllowAngularDev");

// Authentication & Authorization (order matters)

app.UseStaticFiles();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
