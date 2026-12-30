using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261229215401_Create_Datebase : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "organizations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Industry = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Website = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_organizations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "skills",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_skills", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Pending"),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "notifications",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<int>(type: "int", nullable: false),
                Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                IsRead = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notifications", x => x.Id);
                table.ForeignKey(
                    name: "FK_notifications_users_UserId",
                    column: x => x.UserId,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "organizationMembers",
            columns: table => new
            {
                UserId = table.Column<int>(type: "int", nullable: false),
                OrganizationId = table.Column<int>(type: "int", nullable: false),
                CanEmploy = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                CanMentor = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                Expertise = table.Column<string>(type: "nvarchar(max)", nullable: true),
                MaxTeams = table.Column<int>(type: "int", nullable: false, defaultValue: 3)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_organizationMembers", x => x.UserId);
                table.ForeignKey(
                    name: "FK_organizationMembers_organizations_OrganizationId",
                    column: x => x.OrganizationId,
                    principalTable: "organizations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_organizationMembers_users_UserId",
                    column: x => x.UserId,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "studentProfiles",
            columns: table => new
            {
                UserId = table.Column<int>(type: "int", nullable: false),
                UniversityNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Major = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                AvailableFrom = table.Column<DateOnly>(type: "date", nullable: true),
                AvailableTo = table.Column<DateOnly>(type: "date", nullable: true),
                WeeklyHours = table.Column<int>(type: "int", nullable: true),
                Interests = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_studentProfiles", x => x.UserId);
                table.ForeignKey(
                    name: "FK_studentProfiles_users_UserId",
                    column: x => x.UserId,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "projects",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EmployerId = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DurationWeeks = table.Column<int>(type: "int", nullable: false),
                Capacity = table.Column<int>(type: "int", nullable: false),
                ExpectedOutputs = table.Column<string>(type: "nvarchar(max)", nullable: false),
                WeeklyHours = table.Column<int>(type: "int", nullable: true),
                MentorshipCommitment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Draft"),
                ExpiresAt = table.Column<DateOnly>(type: "date", nullable: true),
                FinalEvaluation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CompletionStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CompletionRequestedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CompletionCoordinatorId = table.Column<int>(type: "int", nullable: true),
                CoordinatorComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_projects", x => x.Id);
                table.CheckConstraint("ck_projects_capacity", "\"Capacity\" > 0");
                table.CheckConstraint("ck_projects_duration_weeks", "\"DurationWeeks\" > 0");
                table.ForeignKey(
                    name: "FK_projects_organizationMembers_EmployerId",
                    column: x => x.EmployerId,
                    principalTable: "organizationMembers",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_projects_users_CompletionCoordinatorId",
                    column: x => x.CompletionCoordinatorId,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "priorProjects",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_priorProjects", x => x.Id);
                table.ForeignKey(
                    name: "FK_priorProjects_studentProfiles_StudentId",
                    column: x => x.StudentId,
                    principalTable: "studentProfiles",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "studentSkills",
            columns: table => new
            {
                StudentId = table.Column<int>(type: "int", nullable: false),
                SkillId = table.Column<int>(type: "int", nullable: false),
                Level = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_studentSkills", x => new { x.StudentId, x.SkillId });
                table.ForeignKey(
                    name: "FK_studentSkills_skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_studentSkills_studentProfiles_StudentId",
                    column: x => x.StudentId,
                    principalTable: "studentProfiles",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "applications",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProjectId = table.Column<int>(type: "int", nullable: false),
                StudentId = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Submitted"),
                SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_applications", x => x.Id);
                table.ForeignKey(
                    name: "FK_applications_projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_applications_studentProfiles_StudentId",
                    column: x => x.StudentId,
                    principalTable: "studentProfiles",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "briefReviews",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProjectId = table.Column<int>(type: "int", nullable: false),
                CoordinatorId = table.Column<int>(type: "int", nullable: false),
                Decision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DecidedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_briefReviews", x => x.Id);
                table.ForeignKey(
                    name: "FK_briefReviews_projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_briefReviews_users_CoordinatorId",
                    column: x => x.CoordinatorId,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "milestones",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProjectId = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Pending")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_milestones", x => x.Id);
                table.ForeignKey(
                    name: "FK_milestones_projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "projectSkills",
            columns: table => new
            {
                ProjectId = table.Column<int>(type: "int", nullable: false),
                SkillId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_projectSkills", x => new { x.ProjectId, x.SkillId });
                table.ForeignKey(
                    name: "FK_projectSkills_projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_projectSkills_skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "teams",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProjectId = table.Column<int>(type: "int", nullable: false),
                MentorId = table.Column<int>(type: "int", nullable: true),
                FormedById = table.Column<int>(type: "int", nullable: false),
                SharedDeliverables = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_teams", x => x.Id);
                table.ForeignKey(
                    name: "FK_teams_organizationMembers_MentorId",
                    column: x => x.MentorId,
                    principalTable: "organizationMembers",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_teams_projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_teams_users_FormedById",
                    column: x => x.FormedById,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "priorProjectSkills",
            columns: table => new
            {
                PriorProjectId = table.Column<int>(type: "int", nullable: false),
                SkillId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_priorProjectSkills", x => new { x.PriorProjectId, x.SkillId });
                table.ForeignKey(
                    name: "FK_priorProjectSkills_priorProjects_PriorProjectId",
                    column: x => x.PriorProjectId,
                    principalTable: "priorProjects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_priorProjectSkills_skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "skillEvidence",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<int>(type: "int", nullable: false),
                SkillId = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_skillEvidence", x => x.Id);
                table.ForeignKey(
                    name: "FK_skillEvidence_studentSkills_StudentId_SkillId",
                    columns: x => new { x.StudentId, x.SkillId },
                    principalTable: "studentSkills",
                    principalColumns: new[] { "StudentId", "SkillId" },
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "applicationHistory",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ApplicationId = table.Column<int>(type: "int", nullable: false),
                ChangedById = table.Column<int>(type: "int", nullable: false),
                NewStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_applicationHistory", x => x.Id);
                table.ForeignKey(
                    name: "FK_applicationHistory_applications_ApplicationId",
                    column: x => x.ApplicationId,
                    principalTable: "applications",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_applicationHistory_users_ChangedById",
                    column: x => x.ChangedById,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "milestoneSkills",
            columns: table => new
            {
                MilestoneId = table.Column<int>(type: "int", nullable: false),
                SkillId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_milestoneSkills", x => new { x.MilestoneId, x.SkillId });
                table.ForeignKey(
                    name: "FK_milestoneSkills_milestones_MilestoneId",
                    column: x => x.MilestoneId,
                    principalTable: "milestones",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_milestoneSkills_skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "teamMembers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TeamId = table.Column<int>(type: "int", nullable: false),
                ApplicationId = table.Column<int>(type: "int", nullable: false),
                RoleTitle = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Invited"),
                JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_teamMembers", x => x.Id);
                table.ForeignKey(
                    name: "FK_teamMembers_applications_ApplicationId",
                    column: x => x.ApplicationId,
                    principalTable: "applications",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_teamMembers_teams_TeamId",
                    column: x => x.TeamId,
                    principalTable: "teams",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "completionSkills",
            columns: table => new
            {
                TeamMemberId = table.Column<int>(type: "int", nullable: false),
                SkillId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_completionSkills", x => new { x.TeamMemberId, x.SkillId });
                table.ForeignKey(
                    name: "FK_completionSkills_skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_completionSkills_teamMembers_TeamMemberId",
                    column: x => x.TeamMemberId,
                    principalTable: "teamMembers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "tasks",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MilestoneId = table.Column<int>(type: "int", nullable: false),
                AssigneeId = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Regular"),
                Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                AcceptanceCriteria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Deadline = table.Column<DateOnly>(type: "date", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Todo")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tasks", x => x.Id);
                table.ForeignKey(
                    name: "FK_tasks_milestones_MilestoneId",
                    column: x => x.MilestoneId,
                    principalTable: "milestones",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_tasks_teamMembers_AssigneeId",
                    column: x => x.AssigneeId,
                    principalTable: "teamMembers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "submissions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TaskId = table.Column<int>(type: "int", nullable: false),
                VersionNo = table.Column<int>(type: "int", nullable: false),
                ProgressNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Draft"),
                IsLate = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_submissions", x => x.Id);
                table.ForeignKey(
                    name: "FK_submissions_tasks_TaskId",
                    column: x => x.TaskId,
                    principalTable: "tasks",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "reviews",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SubmissionId = table.Column<int>(type: "int", nullable: false),
                MentorId = table.Column<int>(type: "int", nullable: false),
                Decision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Feedback = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_reviews", x => x.Id);
                table.ForeignKey(
                    name: "FK_reviews_organizationMembers_MentorId",
                    column: x => x.MentorId,
                    principalTable: "organizationMembers",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_reviews_submissions_SubmissionId",
                    column: x => x.SubmissionId,
                    principalTable: "submissions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "submissionItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SubmissionId = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_submissionItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_submissionItems_submissions_SubmissionId",
                    column: x => x.SubmissionId,
                    principalTable: "submissions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_applicationHistory_ApplicationId",
            table: "applicationHistory",
            column: "ApplicationId");

        migrationBuilder.CreateIndex(
            name: "IX_applicationHistory_ChangedById",
            table: "applicationHistory",
            column: "ChangedById");

        migrationBuilder.CreateIndex(
            name: "IX_applications_ProjectId_StudentId",
            table: "applications",
            columns: new[] { "ProjectId", "StudentId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_applications_StudentId",
            table: "applications",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_briefReviews_CoordinatorId",
            table: "briefReviews",
            column: "CoordinatorId");

        migrationBuilder.CreateIndex(
            name: "IX_briefReviews_ProjectId",
            table: "briefReviews",
            column: "ProjectId");

        migrationBuilder.CreateIndex(
            name: "IX_completionSkills_SkillId",
            table: "completionSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_milestones_ProjectId",
            table: "milestones",
            column: "ProjectId");

        migrationBuilder.CreateIndex(
            name: "IX_milestoneSkills_SkillId",
            table: "milestoneSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_notifications_UserId",
            table: "notifications",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_organizationMembers_OrganizationId",
            table: "organizationMembers",
            column: "OrganizationId");

        migrationBuilder.CreateIndex(
            name: "IX_priorProjects_StudentId",
            table: "priorProjects",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_priorProjectSkills_SkillId",
            table: "priorProjectSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_projects_CompletionCoordinatorId",
            table: "projects",
            column: "CompletionCoordinatorId");

        migrationBuilder.CreateIndex(
            name: "IX_projects_EmployerId",
            table: "projects",
            column: "EmployerId");

        migrationBuilder.CreateIndex(
            name: "IX_projectSkills_SkillId",
            table: "projectSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_reviews_MentorId",
            table: "reviews",
            column: "MentorId");

        migrationBuilder.CreateIndex(
            name: "IX_reviews_SubmissionId",
            table: "reviews",
            column: "SubmissionId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_skillEvidence_StudentId_SkillId",
            table: "skillEvidence",
            columns: new[] { "StudentId", "SkillId" });

        migrationBuilder.CreateIndex(
            name: "IX_skills_Name",
            table: "skills",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_studentProfiles_UniversityNumber",
            table: "studentProfiles",
            column: "UniversityNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_studentSkills_SkillId",
            table: "studentSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_submissionItems_SubmissionId",
            table: "submissionItems",
            column: "SubmissionId");

        migrationBuilder.CreateIndex(
            name: "IX_submissions_TaskId_VersionNo",
            table: "submissions",
            columns: new[] { "TaskId", "VersionNo" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_tasks_AssigneeId",
            table: "tasks",
            column: "AssigneeId");

        migrationBuilder.CreateIndex(
            name: "IX_tasks_MilestoneId",
            table: "tasks",
            column: "MilestoneId");

        migrationBuilder.CreateIndex(
            name: "IX_teamMembers_ApplicationId",
            table: "teamMembers",
            column: "ApplicationId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_teamMembers_TeamId",
            table: "teamMembers",
            column: "TeamId");

        migrationBuilder.CreateIndex(
            name: "IX_teams_FormedById",
            table: "teams",
            column: "FormedById");

        migrationBuilder.CreateIndex(
            name: "IX_teams_MentorId",
            table: "teams",
            column: "MentorId");

        migrationBuilder.CreateIndex(
            name: "IX_teams_ProjectId",
            table: "teams",
            column: "ProjectId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_users_Email",
            table: "users",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "applicationHistory");

        migrationBuilder.DropTable(
            name: "briefReviews");

        migrationBuilder.DropTable(
            name: "completionSkills");

        migrationBuilder.DropTable(
            name: "milestoneSkills");

        migrationBuilder.DropTable(
            name: "notifications");

        migrationBuilder.DropTable(
            name: "priorProjectSkills");

        migrationBuilder.DropTable(
            name: "projectSkills");

        migrationBuilder.DropTable(
            name: "reviews");

        migrationBuilder.DropTable(
            name: "skillEvidence");

        migrationBuilder.DropTable(
            name: "submissionItems");

        migrationBuilder.DropTable(
            name: "priorProjects");

        migrationBuilder.DropTable(
            name: "studentSkills");

        migrationBuilder.DropTable(
            name: "submissions");

        migrationBuilder.DropTable(
            name: "skills");

        migrationBuilder.DropTable(
            name: "tasks");

        migrationBuilder.DropTable(
            name: "milestones");

        migrationBuilder.DropTable(
            name: "teamMembers");

        migrationBuilder.DropTable(
            name: "applications");

        migrationBuilder.DropTable(
            name: "teams");

        migrationBuilder.DropTable(
            name: "studentProfiles");

        migrationBuilder.DropTable(
            name: "projects");

        migrationBuilder.DropTable(
            name: "organizationMembers");

        migrationBuilder.DropTable(
            name: "organizations");

        migrationBuilder.DropTable(
            name: "users");
    }
}
