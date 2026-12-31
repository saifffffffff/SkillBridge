using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SkillBridge.Api.Filters;
using SkillBridge.Api.Identity;
using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Common.Authorization;
using SkillBridge.Application.Features.Authentication.Services;
using SkillBridge.Application.Features.Authentication.Validators;
using SkillBridge.Infrastructure.Data;
using SkillBridge.Infrastructure.Data.Repositories;
using SkillBridge.Infrastructure.Security;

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
        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<IOrganizationMemberRepository, OrganizationMemberRepository>();
        services.AddScoped<ISkillRepository, SkillRepository>();
        services.AddScoped<IStudentSkillRepository, StudentSkillRepository>();
        services.AddScoped<ISkillEvidenceRepository, SkillEvidenceRepository>();
        services.AddScoped<IPriorProjectRepository, PriorProjectRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IBriefReviewRepository, BriefReviewRepository>();
        services.AddScoped<IApplicationRepository, ApplicationRepository>();
        services.AddScoped<IApplicationStatusChangeRepository, ApplicationStatusChangeRepository>();
        services.AddScoped<ITeamRepository, TeamRepository>();
        services.AddScoped<ITeamMemberRepository, TeamMemberRepository>();
        services.AddScoped<IMilestoneRepository, MilestoneRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<ISubmissionRepository, SubmissionRepository>();
        services.AddScoped<ISubmissionItemRepository, SubmissionItemRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

        return services;
    }
    public static IServiceCollection AddFilters(this IServiceCollection services )
    {
        services.AddScoped<ValidateRequestFilter>();

        return services;
    }
    public static IServiceCollection AddAuthenticationFeature(this IServiceCollection services, IConfiguration configuration)
    {
        
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(options => Encoding.UTF8.GetByteCount(options.Key) >= 32, "Jwt:Key must be at least 32 bytes.")
            .Validate(options => options.ExpiresInMinutes > 0, "Jwt:ExpiresInMinutes must be greater than 0.")
            .ValidateOnStart();

        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRegistrationService, RegistrationService>();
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
                
                ClockSkew = TimeSpan.Zero // asp .net adds a default extra time to token expiration specified in the configuration this avoid any extra time
            }; 
            
        });


        services.AddAuthorization(options =>
        {
            options.AddPolicy(Permissions.Mentor, policy =>
            {
                policy.RequireRole(Roles.OrganizationMember);
                policy.RequireClaim(Permissions.ClaimType, Permissions.Mentor);
            });

            options.AddPolicy(Permissions.Employ, policy =>
            {
                policy.RequireRole(Roles.OrganizationMember);
                policy.RequireClaim(Permissions.ClaimType, Permissions.Employ);
            });

            
        });

        return services;
    }
}
