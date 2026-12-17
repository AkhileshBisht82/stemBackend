using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using STEMApp.API;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Application.Services;
using STEMApp.Core.Interfaces;
using STEMApp.Infrastructure.Data;
using STEMApp.Infrastructure.DependencyInjection;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ===== Services =====
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new UserRoleJsonConverter()));
builder.Services.AddEndpointsApiExplorer();

// Swagger with JWT support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "STEM App API (Makerzoid-style)",
        Version = "v1",
        Description = "Backend API for STEM building + coding robot kits. Includes Auth, Kits, Models, Courses, Projects and Progress.",
        Contact = new OpenApiContact { Name = "STEM Team", Email = "support@stemapp.example.com" }
    });

    // JWT Bearer
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document, null)] = new List<string>()
    });
    c.OperationFilter<BearerAuthOperationFilter>();
});

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT signing key must be configured through Jwt:Key or Jwt__Key.");
if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("JWT signing key must be at least 32 bytes long.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "STEMApp",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "STEMAppUsers",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userIdValue = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? context.Principal?.FindFirst("sub")?.Value;
                var role = context.Principal?.FindFirst(ClaimTypes.Role)?.Value;
                if (!Guid.TryParse(userIdValue, out var userId) || string.IsNullOrWhiteSpace(role))
                {
                    context.Fail("The token does not contain a valid user identity.");
                    return;
                }

                var dbContext = context.HttpContext.RequestServices.GetRequiredService<STEMAppDbContext>();
                var currentRole = await dbContext.Users
                    .AsNoTracking()
                    .Where(user => user.Id == userId && !user.IsDeleted && user.IsEmailVerified)
                    .Select(user => (string?)user.Role.ToString())
                    .SingleOrDefaultAsync(context.HttpContext.RequestAborted);
                if (!string.Equals(currentRole, role, StringComparison.Ordinal))
                    context.Fail("The account is no longer active or its permissions have changed.");
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.Configure<PaymentOptions>(builder.Configuration.GetSection("Payments"));

if (builder.Configuration["Payments:Provider"] == "Razorpay")
    builder.Services.AddHttpClient<IPaymentGateway, RazorpayGateway>();
else
    builder.Services.AddSingleton<IPaymentGateway, FakePaymentGateway>();

builder.Services.AddScoped<IPaymentService, PaymentService>();

// Infrastructure + Application services
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.IsDevelopment());

// CORS (for mobile / web clients)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();
app.UseStaticFiles();

// Apply database migrations at startup; seed sample data only in Development.
using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<STEMAppDbContext>();
        await dbContext.Database.MigrateAsync();

        //if (app.Environment.IsDevelopment())
        //{
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            await SeedData.InitializeAsync(uow);
        //}

        var adminUnitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        await AdminAccountProvisioner.ProvisionAsync(adminUnitOfWork, builder.Configuration);
    }
    catch (Exception ex)
    {
        app.Logger.LogCritical(ex, "Startup initialization (migrations/seed/admin provisioning) failed.");
        throw;
    }
}

// ===== Middleware =====
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "STEM App API v1");
        c.RoutePrefix = "swagger"; // https://localhost:xxxx/swagger
        c.ConfigObject.PersistAuthorization = true;
    });
//}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
