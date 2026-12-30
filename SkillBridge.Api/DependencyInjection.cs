using Microsoft.EntityFrameworkCore;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Infrastructure.Data;
using SkillBridge.Infrastructure.Data.Repositories;

namespace SkillBridge.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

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
}
