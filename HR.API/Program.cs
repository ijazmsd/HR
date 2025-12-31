using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.OpenApi.Models;
using HR.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using HR.IoC;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using HR.Shared.JwtConfig;
using System.Text;
using HR.API.Middlewares;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using Amazon.S3;

var builder = WebApplication.CreateSlimBuilder(args);

// For Cors Setting
builder.Services.AddCors(options =>
{
    options.AddPolicy("Trusted", p =>
    {
        p.WithOrigins("http://localhost:4200", "https://d3u7w6qg9m95mp.cloudfront.net", "http://hr.hashboard.s3-website-us-east-1.amazonaws.com")
         .AllowAnyHeader().AllowAnyMethod().AllowCredentials();
    });
});

builder.Services.AddDataProtection()
            .UseCryptographicAlgorithms(new AuthenticatedEncryptorConfiguration()
            {
                ValidationAlgorithm = ValidationAlgorithm.HMACSHA256
            });

builder.Services.AddAutoMapper(typeof(Program));

// Register the Swagger generator, defining 1 or more Swagger documents
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "HR System API", Version = "V1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter into field the word 'Bearer' following by space and JWT",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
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
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

builder.Services.AddControllers();
builder.Services.AddMvc();

var supportedCultures = new[]
{
    new CultureInfo("en-US"), // Default culture (English)
    new CultureInfo("ar")     // Arabic culture
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en-US");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

builder.Services.AddDbContext<HRDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default"), sqlServerOptions =>
    {
        sqlServerOptions.MigrationsAssembly("HR.Infrastructure");
    });
});

builder.Services.AddDbContext<LoggingDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
}, ServiceLifetime.Transient);

var jwtAppSettingOptions = builder.Configuration.GetSection("JwtConfiguration");

// Configure JwtIssuerOptions
builder.Services.Configure<JwtIssuerOptions>(options =>
{
    options.Issuer = jwtAppSettingOptions[nameof(JwtIssuerOptions.Issuer)];
    options.Audience = jwtAppSettingOptions[nameof(JwtIssuerOptions.Audience)];
    options.SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration?.GetSection("JwtConfiguration")["Key"])), SecurityAlgorithms.HmacSha256);
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(configureOptions =>
{
    configureOptions.ClaimsIssuer = jwtAppSettingOptions[nameof(JwtIssuerOptions.Issuer)];
    configureOptions.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtAppSettingOptions[nameof(JwtIssuerOptions.Issuer)],
        ValidateAudience = true,
        ValidAudience = jwtAppSettingOptions[nameof(JwtIssuerOptions.Audience)],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration?.GetSection("JwtConfiguration")["Key"])),
        RequireExpirationTime = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
    configureOptions.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Add("Token-Expired", "true");
            }
            return Task.CompletedTask;
        }
    };
    configureOptions.SaveToken = true;
    configureOptions.RequireHttpsMetadata = false;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Role", policy => policy.RequireClaim(JwtCustomClaimNames.Role, "Admin"));
    options.AddPolicy("Role", policy => policy.RequireClaim(JwtCustomClaimNames.Role, "Client"));
});

builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
builder.Services.AddAWSService<IAmazonS3>();
DependencyContainer.RegisterApiServices(builder.Services);
DependencyContainer.RegisterApiRepositories(builder.Services);

var app = builder.Build();

app.UseSwagger();

if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseHsts();
}

app.UseMiddleware<ExceptionMiddleware>();
//app.UseMiddleware<JwtMiddleware>();
app.UseRouting();

app.Use((context, next) =>
{
    if (context.Request.Method == "OPTIONS")
    {
        context.Response.Headers.Append("Access-Control-Allow-Origin", context.Request.Headers["Origin"]);
        context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
        context.Response.Headers.Append("Access-Control-Allow-Headers", "Content-Type, Authorization");
        context.Response.Headers.Append("Access-Control-Allow-Credentials", "true");
        context.Response.StatusCode = 204;
        return Task.CompletedTask;
    }
    return next();
});

// Use CORS policy
app.UseCors("Trusted");

// Use authentication
app.UseAuthentication();

// Use authorization
app.UseAuthorization();

app.UseEndpoints(endpoints =>
{
    endpoints.MapDefaultControllerRoute();
    endpoints.MapControllers();
});

app.UseHttpsRedirection();

if (Convert.ToString(builder.Configuration["LogAPICalls"]) == "1")
    app.UseRequestLogging();

app.UseSwaggerUI(c =>
{
    c.DocumentTitle = "Hashboard - Swagger UI";
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hashboard V1");
    c.RoutePrefix = string.Empty;
});

app.Run();
