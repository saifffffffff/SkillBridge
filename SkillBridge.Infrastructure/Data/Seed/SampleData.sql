-- Local development only. Fills the database with sample data, so every screen has something to show.
-- Run DevelopmentTestUser.sql first. Running this file a second time changes nothing.
-- All people and organizations are invented. Every user has the password Local-Test-User-1.
-- The dates are counted from today, so the data fits the day you run it.

SET NOCOUNT ON;
SET XACT_ABORT ON; -- any error cancels the whole file

IF NOT EXISTS (SELECT 1 FROM users WHERE Email = N'student@skillbridge.test')
    THROW 50000, 'Run DevelopmentTestUser.sql first.', 1;

IF EXISTS (SELECT 1 FROM projects WHERE Title = N'Clinic booking website')
BEGIN
    PRINT 'The sample data is already there.';
    RETURN;
END

BEGIN TRANSACTION;

DECLARE @Now datetime2 = SYSUTCDATETIME();
DECLARE @Today date = CAST(@Now AS date);
DECLARE @PasswordHash nvarchar(255) = (SELECT PasswordHash FROM users WHERE Email = N'student@skillbridge.test');
DECLARE @CoordinatorId int = (SELECT Id FROM users WHERE Email = N'coordinator@skillbridge.test');

-- ===== Organizations and users =====

INSERT INTO organizations (Name, Industry) VALUES
    (N'Olive Tree Software', N'Software'),
    (N'Blue Desert Studio', N'Design');

INSERT INTO users (FullName, Email, PasswordHash, Role, Status)
SELECT person.FullName, person.Email, @PasswordHash, person.Role, N'Active'
FROM (VALUES
    (N'Huda Salem', N'huda.coordinator@skillbridge.test', N'Coordinator'), -- not an admin
    (N'Rana Haddad', N'rana.employer@skillbridge.test', N'OrganizationMember'),
    (N'Lina Masri', N'lina.mentor@skillbridge.test', N'OrganizationMember'),
    (N'Sara Khalil', N'sara@skillbridge.test', N'Student'),
    (N'Omar Nasser', N'omar@skillbridge.test', N'Student'),
    (N'Noor Saleh', N'noor@skillbridge.test', N'Student'),
    (N'Hamzah Odeh', N'hamzah@skillbridge.test', N'Student'),
    (N'Dana Qasem', N'dana@skillbridge.test', N'Student')
) AS person (FullName, Email, Role);

INSERT INTO organizationMembers (UserId, OrganizationId, CanEmploy, CanMentor, Expertise)
SELECT users.Id, organizations.Id, member.CanEmploy, member.CanMentor, member.Expertise
FROM (VALUES
    (N'rana.employer@skillbridge.test', N'Olive Tree Software', 1, 0, NULL),
    (N'lina.mentor@skillbridge.test', N'Blue Desert Studio', 0, 1, N'Web design and frontend')
) AS member (Email, Organization, CanEmploy, CanMentor, Expertise)
JOIN users ON users.Email = member.Email
JOIN organizations ON organizations.Name = member.Organization;

-- ===== Student profiles =====

INSERT INTO studentProfiles (UserId, UniversityNumber, Major)
SELECT users.Id, student.UniversityNumber, student.Major
FROM (VALUES
    (N'sara@skillbridge.test', N'SAMPLE-01', N'Computer Science'),
    (N'omar@skillbridge.test', N'SAMPLE-02', N'Software Engineering'),
    (N'noor@skillbridge.test', N'SAMPLE-03', N'Data Science'),
    (N'hamzah@skillbridge.test', N'SAMPLE-04', N'Computer Science'),
    (N'dana@skillbridge.test', N'SAMPLE-05', N'Graphic Design')
) AS student (Email, UniversityNumber, Major)
JOIN users ON users.Email = student.Email;

-- Only the empty fields are filled, so a profile somebody already edited stays as it is.
UPDATE studentProfiles
SET AvailableFrom = ISNULL(AvailableFrom, DATEADD(day, -120, @Today)),
    AvailableTo = ISNULL(AvailableTo, DATEADD(day, 240, @Today)),
    WeeklyHours = ISNULL(WeeklyHours, 15),
    Interests = ISNULL(Interests, N'Web applications and teamwork')
WHERE UserId IN (SELECT Id FROM users WHERE Role = N'Student' AND Email LIKE N'%@skillbridge.test');

INSERT INTO studentSkills (StudentId, SkillId, Level)
SELECT users.Id, skills.Id, item.Level
FROM (VALUES
    (N'student@skillbridge.test', N'C#', N'Advanced'),
    (N'student@skillbridge.test', N'SQL', N'Intermediate'),
    (N'student@skillbridge.test', N'ASP.NET Core', N'Intermediate'),
    (N'student@skillbridge.test', N'HTML', N'Intermediate'),
    (N'student@skillbridge.test', N'CSS', N'Beginner'),
    (N'student@skillbridge.test', N'Git', N'Intermediate'),
    (N'sara@skillbridge.test', N'HTML', N'Advanced'),
    (N'sara@skillbridge.test', N'CSS', N'Advanced'),
    (N'sara@skillbridge.test', N'JavaScript', N'Intermediate'),
    (N'sara@skillbridge.test', N'React', N'Intermediate'),
    (N'omar@skillbridge.test', N'C#', N'Intermediate'),
    (N'omar@skillbridge.test', N'SQL', N'Advanced'),
    (N'omar@skillbridge.test', N'Git', N'Intermediate'),
    (N'omar@skillbridge.test', N'Software Testing', N'Advanced'),
    (N'noor@skillbridge.test', N'Python', N'Advanced'),
    (N'noor@skillbridge.test', N'SQL', N'Intermediate'),
    (N'noor@skillbridge.test', N'HTML', N'Intermediate'),
    (N'noor@skillbridge.test', N'CSS', N'Intermediate'),
    (N'noor@skillbridge.test', N'JavaScript', N'Advanced'),
    (N'hamzah@skillbridge.test', N'Java', N'Advanced'),
    (N'hamzah@skillbridge.test', N'HTML', N'Beginner'),
    (N'hamzah@skillbridge.test', N'CSS', N'Beginner'),
    (N'hamzah@skillbridge.test', N'JavaScript', N'Beginner'),
    (N'dana@skillbridge.test', N'UI/UX Design', N'Advanced'),
    (N'dana@skillbridge.test', N'HTML', N'Intermediate'),
    (N'dana@skillbridge.test', N'CSS', N'Advanced'),
    (N'dana@skillbridge.test', N'JavaScript', N'Beginner')
) AS item (Email, Skill, Level)
JOIN users ON users.Email = item.Email
JOIN skills ON skills.Name = item.Skill
WHERE NOT EXISTS (SELECT 1 FROM studentSkills WHERE StudentId = users.Id AND SkillId = skills.Id);

INSERT INTO skillEvidence (StudentId, SkillId, Title, Url)
SELECT users.Id, skills.Id, item.Title, item.Url
FROM (VALUES
    (N'student@skillbridge.test', N'C#', N'Course project', N'https://example.com/student/csharp-project'),
    (N'sara@skillbridge.test', N'CSS', N'Personal website', N'https://example.com/sara/website'),
    (N'noor@skillbridge.test', N'Python', N'Data analysis notebook', N'https://example.com/noor/notebook'),
    (N'dana@skillbridge.test', N'UI/UX Design', N'Design samples', N'https://example.com/dana/designs')
) AS item (Email, Skill, Title, Url)
JOIN users ON users.Email = item.Email
JOIN skills ON skills.Name = item.Skill;

INSERT INTO priorProjects (StudentId, Title, Description)
SELECT users.Id, item.Title, item.Description
FROM (VALUES
    (N'student@skillbridge.test', N'Grade calculator', N'A small console program for a programming course.'),
    (N'sara@skillbridge.test', N'Recipe website', N'A website with recipes and a search box.')
) AS item (Email, Title, Description)
JOIN users ON users.Email = item.Email;

INSERT INTO priorProjectSkills (PriorProjectId, SkillId)
SELECT priorProjects.Id, skills.Id
FROM (VALUES (N'Grade calculator', N'C#'), (N'Recipe website', N'HTML'), (N'Recipe website', N'CSS')) AS item (Title, Skill)
JOIN priorProjects ON priorProjects.Title = item.Title
JOIN skills ON skills.Name = item.Skill;

-- ===== Projects, one for each situation =====
-- CreatedDay, StartDay and ExpiresDay are numbers of days from today.

INSERT INTO projects (EmployerId, Title, Description, DurationWeeks, Capacity, ExpectedOutputs, MentorshipCommitment, WeeklyHours, Status, CreatedAt, StartDate, ExpiresAt)
SELECT users.Id, item.Title, item.Description, item.Weeks, item.Capacity, item.Outputs, N'One meeting a week and written feedback.', 10, item.Status,
    DATEADD(day, item.CreatedDay, @Now), DATEADD(day, item.StartDay, @Today), DATEADD(day, item.ExpiresDay, @Today)
FROM (VALUES
    (N'employer@skillbridge.test', N'Clinic booking website', N'A website where patients book an appointment at a small clinic.', 8, 2, N'A working website and its source code.', N'Completed', -95, -70, -75),
    (N'employer@skillbridge.test', N'Inventory tracking system', N'A system that follows the products in a small warehouse.', 8, 2, N'An API, a database and tests.', N'Published', -50, -28, 10),
    (N'employer@skillbridge.test', N'Restaurant menu app', N'An app that shows the menu and the daily offers of a restaurant.', 5, 2, N'A working app and a short guide.', N'Published', -12, 14, 7),
    (N'employer@skillbridge.test', N'Student club website', N'A website for the events and members of a student club.', 6, 2, N'A responsive website.', N'Published', -10, 21, 14),
    (N'rana.employer@skillbridge.test', N'Library search page', N'A page to search for books by title, writer or subject.', 4, 1, N'A search page connected to a database.', N'Published', -6, 28, 20),
    (N'rana.employer@skillbridge.test', N'Sales dashboard', N'Charts that explain the monthly sales of a shop.', 6, 1, N'A dashboard with at least three charts.', N'PendingReview', -1, 30, 25),
    (N'employer@skillbridge.test', N'Company blog', N'A blog.', 4, 1, N'A website.', N'Returned', -8, 30, 20),
    (N'rana.employer@skillbridge.test', N'Data entry work', N'Typing old paper forms into the computer.', 12, 3, N'Completed tables.', N'Rejected', -20, 10, 5),
    (N'employer@skillbridge.test', N'Winter event page', N'A page with the program of a winter event.', 2, 1, N'One web page.', N'Published', -40, -2, -5),
    (N'rana.employer@skillbridge.test', N'Course survey tool', N'A short survey about the quality of a course.', 3, 1, N'A survey page and a results page.', N'Archived', -90, -40, -50)
) AS item (Employer, Title, Description, Weeks, Capacity, Outputs, Status, CreatedDay, StartDay, ExpiresDay)
JOIN users ON users.Email = item.Employer;

INSERT INTO projectSkills (ProjectId, SkillId)
SELECT projects.Id, skills.Id
FROM (VALUES
    (N'Clinic booking website', N'HTML'), (N'Clinic booking website', N'CSS'),
    (N'Inventory tracking system', N'C#'), (N'Inventory tracking system', N'SQL'),
    (N'Restaurant menu app', N'C#'), (N'Restaurant menu app', N'Git'),
    (N'Student club website', N'HTML'), (N'Student club website', N'CSS'), (N'Student club website', N'JavaScript'),
    (N'Library search page', N'SQL'), (N'Library search page', N'JavaScript'),
    (N'Sales dashboard', N'Python'), (N'Sales dashboard', N'SQL'),
    (N'Company blog', N'HTML'),
    (N'Data entry work', N'SQL'),
    (N'Winter event page', N'HTML'),
    (N'Course survey tool', N'JavaScript')
) AS item (Title, Skill)
JOIN projects ON projects.Title = item.Title
JOIN skills ON skills.Name = item.Skill;

-- The coordinator's decisions, one day after each project was sent.
INSERT INTO briefReviews (ProjectId, CoordinatorId, Decision, Comment, DecidedAt)
SELECT Id, @CoordinatorId,
    CASE Status WHEN N'Returned' THEN N'Flagged' WHEN N'Rejected' THEN N'Rejected' ELSE N'Approved' END,
    CASE Status
        WHEN N'Returned' THEN N'Please explain the topics of the blog and the expected pages.'
        WHEN N'Rejected' THEN N'This work does not teach the students a technical skill.'
    END,
    DATEADD(day, 1, CreatedAt)
FROM projects
WHERE Title IN (N'Clinic booking website', N'Inventory tracking system', N'Restaurant menu app', N'Student club website', N'Library search page',
    N'Company blog', N'Data entry work', N'Winter event page', N'Course survey tool');

INSERT INTO briefReviews (ProjectId, CoordinatorId, Decision, DecidedAt)
SELECT Id, @CoordinatorId, N'Archived', DATEADD(day, -45, @Now) FROM projects WHERE Title = N'Course survey tool';

-- ===== Applications and their history =====

INSERT INTO applications (ProjectId, StudentId, Status, SubmittedAt)
SELECT projects.Id, users.Id, item.Status, DATEADD(day, item.SubmittedDay, @Now)
FROM (VALUES
    (N'Clinic booking website', N'sara@skillbridge.test', N'Accepted', -88),
    (N'Clinic booking website', N'student@skillbridge.test', N'Accepted', -87),
    (N'Clinic booking website', N'hamzah@skillbridge.test', N'Rejected', -86),
    (N'Inventory tracking system', N'student@skillbridge.test', N'Accepted', -45),
    (N'Inventory tracking system', N'omar@skillbridge.test', N'Accepted', -44),
    (N'Restaurant menu app', N'student@skillbridge.test', N'Accepted', -9),
    (N'Restaurant menu app', N'omar@skillbridge.test', N'Accepted', -8),
    (N'Student club website', N'sara@skillbridge.test', N'Submitted', -2),
    (N'Student club website', N'dana@skillbridge.test', N'EligibilityCheck', -4),
    (N'Student club website', N'noor@skillbridge.test', N'Shortlisted', -6),
    (N'Student club website', N'hamzah@skillbridge.test', N'Rejected', -7)
) AS item (Title, Email, Status, SubmittedDay)
JOIN projects ON projects.Title = item.Title
JOIN users ON users.Email = item.Email;

-- Every application starts as Submitted (by the student). The employer makes the other changes.
INSERT INTO applicationHistory (ApplicationId, ChangedById, NewStatus, Note, ChangedAt)
SELECT applications.Id,
    CASE step.Status WHEN N'Submitted' THEN applications.StudentId ELSE projects.EmployerId END,
    step.Status,
    CASE step.Status WHEN N'Accepted' THEN N'Good skills for this project.' WHEN N'Rejected' THEN N'We chose students with more experience.' END,
    DATEADD(hour, step.HoursLater, applications.SubmittedAt)
FROM applications
JOIN projects ON projects.Id = applications.ProjectId
JOIN (VALUES
    (N'Submitted', 0), (N'EligibilityCheck', 12), (N'Shortlisted', 24), (N'Accepted', 40), (N'Rejected', 40)
) AS step (Status, HoursLater)
    ON step.Status = N'Submitted'
    OR step.Status = applications.Status
    OR (step.Status = N'Shortlisted' AND applications.Status = N'Accepted')
WHERE projects.Title IN (N'Clinic booking website', N'Inventory tracking system', N'Restaurant menu app', N'Student club website');

-- ===== Teams =====
-- "Restaurant menu app" has two accepted students and no team, so the coordinator can try forming one.

INSERT INTO teams (ProjectId, MentorId, FormedById, SharedDeliverables, CreatedAt)
SELECT projects.Id, users.Id, @CoordinatorId, item.Deliverables, DATEADD(day, item.CreatedDay, @Now)
FROM (VALUES
    (N'Clinic booking website', N'lina.mentor@skillbridge.test', N'Source code and a short presentation', -72),
    (N'Inventory tracking system', N'mentor@skillbridge.test', N'Source code and a test report', -30)
) AS item (Title, Mentor, Deliverables, CreatedDay)
JOIN projects ON projects.Title = item.Title
JOIN users ON users.Email = item.Mentor;

INSERT INTO teamMembers (TeamId, ApplicationId, RoleTitle, Status, JoinedAt)
SELECT teams.Id, applications.Id, item.RoleTitle, N'Joined', DATEADD(day, 1, teams.CreatedAt)
FROM (VALUES
    (N'Clinic booking website', N'sara@skillbridge.test', N'Frontend developer'),
    (N'Clinic booking website', N'student@skillbridge.test', N'Backend developer'),
    (N'Inventory tracking system', N'student@skillbridge.test', N'Backend developer'),
    (N'Inventory tracking system', N'omar@skillbridge.test', N'Tester')
) AS item (Title, Email, RoleTitle)
JOIN projects ON projects.Title = item.Title
JOIN teams ON teams.ProjectId = projects.Id
JOIN users ON users.Email = item.Email
JOIN applications ON applications.ProjectId = projects.Id AND applications.StudentId = users.Id;

-- ===== Milestones and tasks =====

INSERT INTO milestones (ProjectId, Title, Description, DueDate, Status)
SELECT projects.Id, item.Title, item.Description, DATEADD(day, item.DueDay, @Today), item.Status
FROM (VALUES
    (N'Clinic booking website', N'Design and pages', N'The look of the website and its main pages.', -45, N'Approved'),
    (N'Clinic booking website', N'Booking', N'Patients can choose a time and book it.', -18, N'Approved'),
    (N'Inventory tracking system', N'Database design', N'Tables for products and stock.', -14, N'Approved'),
    (N'Inventory tracking system', N'Products module', N'Add, edit and search products.', -2, N'InProgress'), -- overdue
    (N'Inventory tracking system', N'Stock reports', N'A monthly report about the stock.', 20, N'Pending')    -- waits for the mentor
) AS item (Project, Title, Description, DueDay, Status)
JOIN projects ON projects.Title = item.Project;

INSERT INTO milestoneSkills (MilestoneId, SkillId)
SELECT milestones.Id, skills.Id
FROM (VALUES
    (N'Design and pages', N'HTML'), (N'Design and pages', N'CSS'),
    (N'Booking', N'HTML'), (N'Booking', N'C#'),
    (N'Database design', N'SQL')
) AS item (Milestone, Skill)
JOIN milestones ON milestones.Title = item.Milestone
JOIN skills ON skills.Name = item.Skill;

INSERT INTO tasks (MilestoneId, AssigneeId, Title, AcceptanceCriteria, Deadline, Status)
SELECT milestones.Id, teamMembers.Id, item.Title, item.Criteria, DATEADD(day, item.DeadlineDay, @Today), item.Status
FROM (VALUES
    (N'Design and pages', N'sara@skillbridge.test', N'Page designs', N'Designs for the home, doctors and booking pages.', -55, N'Done'),
    (N'Design and pages', N'student@skillbridge.test', N'Home page', N'The page opens well on a phone and a computer.', -47, N'Done'),
    (N'Booking', N'student@skillbridge.test', N'Booking form', N'A patient cannot book a time that is already taken.', -20, N'Done'),
    (N'Booking', N'sara@skillbridge.test', N'Doctors page', N'Every doctor has a name, a specialty and free times.', -20, N'Done'),
    (N'Database design', N'student@skillbridge.test', N'Tables and relations', N'Every table has a key and the needed relations.', -16, N'Done'),
    (N'Database design', N'omar@skillbridge.test', N'Sample queries', N'Five queries that return correct results.', -15, N'Done'),
    (N'Products module', N'student@skillbridge.test', N'Products API', N'Add, edit, delete and search work without errors.', -3, N'Submitted'),
    (N'Products module', N'omar@skillbridge.test', N'Products tests', N'A test for every operation.', -2, N'ChangesRequested'),
    (N'Stock reports', N'student@skillbridge.test', N'Monthly report', N'The report shows the stock of every product.', 18, N'Todo'),
    (N'Stock reports', N'omar@skillbridge.test', N'Report tests', N'The numbers match the database.', 19, N'Todo')
) AS item (Milestone, Email, Title, Criteria, DeadlineDay, Status)
JOIN milestones ON milestones.Title = item.Milestone
JOIN teams ON teams.ProjectId = milestones.ProjectId
JOIN teamMembers ON teamMembers.TeamId = teams.Id
JOIN applications ON applications.Id = teamMembers.ApplicationId
JOIN users ON users.Id = applications.StudentId AND users.Email = item.Email;

-- ===== Submissions and the mentors' reviews =====

INSERT INTO submissions (TaskId, VersionNo, ProgressNote, Status, IsLate, SubmittedAt)
SELECT tasks.Id, item.VersionNo, item.Note, N'Submitted', item.IsLate, DATEADD(day, item.SubmittedDay, @Now)
FROM (VALUES
    (N'Page designs', 1, N'All three designs are ready.', 0, -57),
    (N'Home page', 1, N'The page is ready for review.', 0, -49),
    (N'Booking form', 1, N'First version of the form.', 0, -26),
    (N'Booking form', 2, N'Fixed the problem with taken times.', 0, -22),
    (N'Doctors page', 1, NULL, 0, -21),
    (N'Tables and relations', 1, N'The diagram is in the link.', 0, -18),
    (N'Sample queries', 1, NULL, 0, -17),
    (N'Products API', 1, N'Search took more time than expected.', 1, -1), -- late, waits for review
    (N'Products tests', 1, N'Tests for add and edit.', 0, -4)
) AS item (Task, VersionNo, Note, IsLate, SubmittedDay)
JOIN tasks ON tasks.Title = item.Task;

INSERT INTO submissionItems (SubmissionId, Type, Url)
SELECT submissions.Id, N'Link', CONCAT(N'https://example.com/work/', LOWER(REPLACE(tasks.Title, N' ', N'-')), N'/v', submissions.VersionNo)
FROM submissions
JOIN tasks ON tasks.Id = submissions.TaskId
WHERE tasks.Title IN (N'Page designs', N'Home page', N'Booking form', N'Doctors page', N'Tables and relations', N'Sample queries', N'Products API', N'Products tests');

INSERT INTO reviews (SubmissionId, MentorId, Decision, Feedback, ReviewedAt)
SELECT submissions.Id, teams.MentorId, item.Decision, item.Feedback, DATEADD(hour, item.HoursLater, submissions.SubmittedAt)
FROM (VALUES
    (N'Page designs', 1, N'Approved', N'Clear and simple designs.', 20),
    (N'Home page', 1, N'Approved', N'Works well on a phone too.', 30),
    (N'Booking form', 1, N'ChangesRequested', N'Two patients can book the same time. Please fix it.', 24),
    (N'Booking form', 2, N'Approved', N'The problem is solved. Good work.', 10),
    (N'Doctors page', 1, N'Approved', N'Complete and easy to read.', 26),
    (N'Tables and relations', 1, N'Approved', N'Good relations between the tables.', 18),
    (N'Sample queries', 1, N'Approved', N'All the results are correct.', 28),
    (N'Products tests', 1, N'ChangesRequested', N'Please add tests for delete and search.', 22)
) AS item (Task, VersionNo, Decision, Feedback, HoursLater)
JOIN tasks ON tasks.Title = item.Task
JOIN submissions ON submissions.TaskId = tasks.Id AND submissions.VersionNo = item.VersionNo
JOIN milestones ON milestones.Id = tasks.MilestoneId
JOIN teams ON teams.ProjectId = milestones.ProjectId;

-- ===== The completed project =====

UPDATE projects
SET FinalEvaluation = N'The team finished every milestone and answered the feedback quickly.',
    CompletionStatus = N'Confirmed',
    CompletionRequestedAt = DATEADD(day, -15, @Now),
    CompletionCoordinatorId = @CoordinatorId,
    CoordinatorComment = N'Well done.',
    CompletedAt = DATEADD(day, -14, @Now)
WHERE Title = N'Clinic booking website';

-- ===== Notifications =====

INSERT INTO notifications (UserId, Message, IsRead, CreatedAt)
SELECT users.Id, item.Message, item.IsRead, DATEADD(day, item.CreatedDay, @Now)
FROM (VALUES
    (N'student@skillbridge.test', N'The project ''Clinic booking website'' is completed.', 1, -14),
    (N'student@skillbridge.test', N'The mentor confirmed the milestone ''Products module''.', 1, -12),
    (N'student@skillbridge.test', N'Your application for ''Restaurant menu app'' is now: Accepted.', 0, -7),
    (N'sara@skillbridge.test', N'The project ''Clinic booking website'' is completed.', 0, -14),
    (N'omar@skillbridge.test', N'The mentor reviewed version 1 of ''Products tests'': ChangesRequested.', 0, -3),
    (N'mentor@skillbridge.test', N'Test Student submitted version 1 of ''Products API''.', 0, -1),
    (N'employer@skillbridge.test', N'Your project ''Company blog'' is incomplete. Read the coordinator''s comment, complete it and send it again.', 0, -7),
    (N'coordinator@skillbridge.test', N'The mentor asked to complete the project ''Clinic booking website''.', 1, -15)
) AS item (Email, Message, IsRead, CreatedDay)
JOIN users ON users.Email = item.Email;

COMMIT TRANSACTION;
PRINT 'The sample data was added.';
