-- Local development only. Seeds test accounts for each role:
-- coordinator, student, employer-only member, mentor-only member, and a member who can do both.
-- All seeded users use the password Local-Test-User-1 (see SkillBridge.Api/SkillBridge.Api.http).
-- Delete these users before any real deployment.

DECLARE @PasswordHash nvarchar(255) = N'AQAAAAIAAYagAAAAENiRrX/J049mfnnC1jzdO2UJjNv64+LPTnMbEwkS33iINgUp+eEFPJJbF+ZjbE5E4g==';
DECLARE @UserId int;
DECLARE @OrganizationId int;

IF NOT EXISTS (SELECT 1 FROM users WHERE Email = N'coordinator@skillbridge.test')
    INSERT INTO users (FullName, Email, PasswordHash, Role, Status)
    VALUES (N'Test Coordinator', N'coordinator@skillbridge.test', @PasswordHash, N'Coordinator', N'Active');

-- This coordinator is an admin, so they can register employers and mentors.
UPDATE users SET IsAdmin = 1 WHERE Email = N'coordinator@skillbridge.test';

-- Organization used by the seeded organization members.
IF NOT EXISTS (SELECT 1 FROM organizations WHERE Name = N'SkillBridge Test Organization')
    INSERT INTO organizations (Name, Industry)
    VALUES (N'SkillBridge Test Organization', N'Software');

SELECT TOP (1) @OrganizationId = Id
FROM organizations
WHERE Name = N'SkillBridge Test Organization'
ORDER BY Id;

-- 1) Student
IF NOT EXISTS (SELECT 1 FROM users WHERE Email = N'student@skillbridge.test')
BEGIN
    INSERT INTO users (FullName, Email, PasswordHash, Role, Status)
    VALUES (N'Test Student', N'student@skillbridge.test', @PasswordHash, N'Student', N'Active');

    SET @UserId = SCOPE_IDENTITY();

    INSERT INTO studentProfiles (UserId, UniversityNumber, Major)
    VALUES (@UserId, N'SEED-0001', N'Software Engineering');
END

-- 2) Organization member who can employ
IF NOT EXISTS (SELECT 1 FROM users WHERE Email = N'employer@skillbridge.test')
BEGIN
    INSERT INTO users (FullName, Email, PasswordHash, Role, Status)
    VALUES (N'Test Employer', N'employer@skillbridge.test', @PasswordHash, N'OrganizationMember', N'Active');

    SET @UserId = SCOPE_IDENTITY();

    INSERT INTO organizationMembers (UserId, OrganizationId, CanEmploy, CanMentor)
    VALUES (@UserId, @OrganizationId, 1, 0);
END

-- 3) Organization member who can mentor
IF NOT EXISTS (SELECT 1 FROM users WHERE Email = N'mentor@skillbridge.test')
BEGIN
    INSERT INTO users (FullName, Email, PasswordHash, Role, Status)
    VALUES (N'Test Mentor', N'mentor@skillbridge.test', @PasswordHash, N'OrganizationMember', N'Active');

    SET @UserId = SCOPE_IDENTITY();

    INSERT INTO organizationMembers (UserId, OrganizationId, CanEmploy, CanMentor)
    VALUES (@UserId, @OrganizationId, 0, 1);
END

-- 4) Organization member who can both employ and mentor
IF NOT EXISTS (SELECT 1 FROM users WHERE Email = N'employer.mentor@skillbridge.test')
BEGIN
    INSERT INTO users (FullName, Email, PasswordHash, Role, Status)
    VALUES (N'Test Employer Mentor', N'employer.mentor@skillbridge.test', @PasswordHash, N'OrganizationMember', N'Active');

    SET @UserId = SCOPE_IDENTITY();

    INSERT INTO organizationMembers (UserId, OrganizationId, CanEmploy, CanMentor)
    VALUES (@UserId, @OrganizationId, 1, 1);
END

-- 5) Skills that projects and students choose from (GET /api/skills)
INSERT INTO skills (Name, Category)
SELECT seed.Name, seed.Category
FROM (VALUES
    (N'C#', N'Programming'),
    (N'Java', N'Programming'),
    (N'Python', N'Programming'),
    (N'JavaScript', N'Programming'),
    (N'HTML', N'Web'),
    (N'CSS', N'Web'),
    (N'ASP.NET Core', N'Web'),
    (N'React', N'Web'),
    (N'SQL', N'Databases'),
    (N'UI/UX Design', N'Design'),
    (N'Software Testing', N'Quality'),
    (N'Git', N'Tools')
) AS seed (Name, Category)
WHERE NOT EXISTS (SELECT 1 FROM skills WHERE skills.Name = seed.Name);
