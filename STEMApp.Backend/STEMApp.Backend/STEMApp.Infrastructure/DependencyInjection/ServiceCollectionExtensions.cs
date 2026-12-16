using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

using Microsoft.Extensions.DependencyInjection;
using STEMApp.Application.Interfaces;
using STEMApp.Application.Services;
using STEMApp.Core.Interfaces;
using STEMApp.Infrastructure.Data;
using STEMApp.Infrastructure.Email;
using STEMApp.Infrastructure.Tenancy;

namespace STEMApp.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, bool isDevelopment)
        {
            var useDevelopmentSender = isDevelopment
                || string.Equals(configuration["Email:UseDevelopmentSender"], "true", StringComparison.OrdinalIgnoreCase);
            var connectionString = configuration.GetConnectionString("STEMApp")
                ?? throw new InvalidOperationException("Connection string 'STEMApp' is not configured.");

            services.AddScoped<ICurrentTenant, CurrentTenant>();
            services.AddDbContext<STEMAppDbContext>(options =>
                options.UseSqlServer(connectionString, sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            if (useDevelopmentSender)
                services.AddScoped<IEmailSender, DevelopmentEmailSender>();
            else
                services.AddScoped<IEmailSender, SmtpEmailSender>();

            // Application Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IKitService, KitService>();
            services.AddScoped<IModelService, ModelService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<IProgressService, ProgressService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IParentRelationshipService, ParentRelationshipService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<ISchoolService, SchoolService>();
            services.AddScoped<ITeacherService, TeacherService>();

            return services;
        }
    }
}
