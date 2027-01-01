using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SkillBridge.Api.Identity;
using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Analytics.Services;
using SkillBridge.Application.Features.Applications.Services;
using SkillBridge.Application.Features.Authentication.Services;
using SkillBridge.Application.Features.Authentication.Validators;
using SkillBridge.Application.Features.Completion.Services;
using SkillBridge.Application.Features.Milestones.Services;
using SkillBridge.Application.Features.Notifications.Services;
using SkillBridge.Application.Features.Portfolio.Services;
using SkillBridge.Application.Features.Projects.Services;
using SkillBridge.Application.Features.Skills.Services;
using SkillBridge.Application.Features.Students.Services;
using SkillBridge.Application.Features.Submissions.Services;
using SkillBridge.Application.Features.Teams.Services;
using SkillBridge.Infrastructure.Data;
using SkillBridge.Infrastructure.Data.Repositories;
using SkillBridge.Infrastructure.Security;
using SkillBridge.Infrastructure.Storage;

namespace SkillBridge.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IOrganizationMemberRepository, OrganizationMemberRepository>();
        services.AddScoped<ISkillRepository, SkillRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IBriefReviewRepository, BriefReviewRepository>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<ITeamRepository, TeamRepository>();
        services.AddScoped<IMilestoneRepository, MilestoneRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<ISubmissionRepository, SubmissionRepository>();
        services.AddScoped<ISubmissionItemRepository, SubmissionItemRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

        return services;
    }

    public static IServiceCollection AddFeatureServices(this IServiceCollection services)
    {
        services.AddScoped<SkillService>();
        services.AddScoped<ProjectService>();
        services.AddScoped<StudentProfileService>();
        services.AddScoped<ApplicationService>();
        services.AddScoped<NotificationService>();
        services.AddScoped<TeamService>();
        services.AddScoped<MilestoneService>();
        services.AddScoped<SubmissionService>();
        services.AddScoped<CompletionService>();
        services.AddScoped<PortfolioService>();
        services.AddScoped<AnalyticsService>();
        services.AddSingleton<IFileStorage, LocalFileStorage>();

        return services;
    }

    public static IServiceCollection AddAuthenticationFeature(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<AuthService>();
        services.AddScoped<RegistrationService>();
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            var jwtOptions = configuration.GetSection(JwtOptions.SectionName);

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ValidIssuer = jwtOptions["Issuer"],
                ValidAudience = jwtOptions["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions["Key"]!)),

                ClockSkew = TimeSpan.Zero // the token ends exactly on time, without the default 5 extra minutes
            };
        });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(Permissions.Mentor, policy => policy.RequireClaim(Permissions.ClaimType, Permissions.Mentor));

            options.AddPolicy(Permissions.RegisterMembers, policy => policy.RequireClaim(Permissions.ClaimType, Permissions.RegisterMembers));

            options.AddPolicy(Permissions.Employ, policy => policy.RequireClaim(Permissions.ClaimType, Permissions.Employ));

            options.AddPolicy(Permissions.ManageSkills, policy => policy.RequireRole(Roles.Coordinator).RequireClaim(Permissions.ClaimType, Permissions.ManageSkills)); 
        });

        return services;
    }
}
