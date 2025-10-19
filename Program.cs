using ClaimOnline.Data.Interface.Repositories;
using ClaimOnline.Data.Repositories;
using ClaimOnline.Model.General;
using ClaimOnline.Service;
using ClaimOnline.Service.Context;
using ClaimOnline.Service.Interface.Services;
using ClaimOnline.Service.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Omu.ValueInjecter;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Swagger Configuration
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CLAIM ONLINE API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Masukkan token JWT (format: Bearer {token})",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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
            new string[] { }
        }
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Dependency Injection
builder.Services.AddScoped<IDbService, DbService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IClaimCategoryService, ClaimCategoryService>();
builder.Services.AddScoped<IClaimStatusService, ClaimStatusService>();
builder.Services.AddScoped<IClaimService, ClaimService>();

builder.Services.AddScoped<IAuthenticationRepositories, AuthenticationRepositories>();
builder.Services.AddScoped<IUserRepositories, UserRepositories>();
builder.Services.AddScoped<IClaimCategoryRepositories, ClaimCategoryRepositories>();
builder.Services.AddScoped<IClaimStatusRepositories, ClaimStatusRepositories>();
builder.Services.AddScoped<IClaimRepositories, ClaimRepositories>();

builder.Services.AddScoped<IUserContext, UserContext>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddScoped<IUserContextService, UserContextService>((provider) =>
{
    var hca = provider.GetRequiredService<IHttpContextAccessor>();
    var configuration = provider.GetRequiredService<IConfiguration>();
    var logger = provider.GetRequiredService<ILogger<UserContextService>>();

    if (hca.HttpContext != null)
    {
        var usernameClaim = hca.HttpContext.User.Identity?.Name;
        if (!string.IsNullOrEmpty(usernameClaim))
        {
            return new UserContextService(usernameClaim, configuration);
        }
    }

    logger.LogError("Cannot resolve user identity from HttpContext.");
    throw new Exception("Cannot claim principal");
});

builder.Services.AddScoped<ISmtpClientService, SmtpClientService>((provider) =>
{
    var smtpSetting = builder.Configuration.GetSection("SmtpSetting").Get<SmtpSetting>();
    var smtpClientService = new SmtpClientService();
    smtpClientService.InjectFrom(smtpSetting);
    return smtpClientService;
});

builder.Services.AddScoped<IJwtService, JwtService>((provider) =>
{
    return new JwtService(builder.Configuration);
});

var secretConfig = builder.Configuration["Jwt:SecretKey"];

var key = Encoding.UTF8.GetBytes(secretConfig ?? throw new Exception("JWT SecretKey not found in configuration."));

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ClockSkew = TimeSpan.Zero
    };

    x.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"JWT Authentication failed: {context.Exception.Message}");
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine($"JWT validated for user: {context.Principal?.Identity?.Name}");
            return Task.CompletedTask;
        },
        OnMessageReceived = context =>
        {
            // HANYA baca dari header Authorization
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                context.Token = authHeader.Substring("Bearer ".Length).Trim();
            }
            else
            {
                Console.WriteLine("Tidak ada token di header Authorization.");
            }
            return Task.CompletedTask;
        }
    };

});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
//app.UseHsts();

app.UseCors(options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
