using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Submissions.DTOs;
using SkillBridge.Application.Features.Teams.Services;
using SkillBridge.Domain.Entities.Delivery;
using SkillBridge.Domain.Enums;
using SkillBridge.Domain.Primitives;
using TaskStatus = SkillBridge.Domain.Enums.TaskStatus;

namespace SkillBridge.Application.Features.Submissions.Services;

public class SubmissionService(
    ISubmissionRepository submissions,
    ISubmissionItemRepository submissionItems,
    ITaskRepository tasks,
    INotificationRepository notifications,
    IFileStorage fileStorage,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork)
{
    private const int MaxFileSizeInMb = 10;
    private static readonly string[] AllowedExtensions =
        [".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx", ".zip", ".png", ".jpg", ".jpeg"];

    /// <summary>Every submission is a new version, so the earlier versions stay in the history.</summary>
    public async Task<Result<SubmissionResponse>> SubmitAsync(int taskId, SubmitWorkRequest request, Stream? file, string? fileName)
    {
        var task = await tasks.GetWithDetailsAsync(taskId);
        if (task is null)
        {
            return Error.NotFound("Task", taskId.ToString());
        }

        if (task.Assignee.Application.StudentId != currentUser.UserId)
        {
            return Error.Forbidden();
        }

        if (task.Milestone.Status != MilestoneStatus.InProgress)
        {
            return Error.BusinessRuleViolation("The mentor has not confirmed this milestone yet, or it is already completed.");
        }

        if (task.Status is TaskStatus.Submitted or TaskStatus.Rejected or TaskStatus.Done)
        {
            return Error.BusinessRuleViolation($"You cannot submit work to this task. Its status is {task.Status}.");
        }

        var hasLink = !string.IsNullOrEmpty(request.Link);
        if (file is null && !hasLink)
        {
            return Error.ValueRequired("A file or a link");
        }

        var now = DateTime.UtcNow;
        var submission = new Submission
        {
            Task = task,
            VersionNo = task.Submissions.Count + 1,
            ProgressNote = request.ProgressNote?.Trim(),
            Status = SubmissionStatus.Submitted,
            IsLate = DateOnly.FromDateTime(now) > task.Deadline,
            SubmittedAt = now
        };

        if (hasLink)
        {
            submission.Items.Add(new SubmissionItem { Type = ItemType.Link, Url = request.Link! });
        }

        if (file is not null)
        {
            var extension = Path.GetExtension(fileName)!.ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                return Error.ValueInvalid("File", $"The allowed types are: {string.Join(", ", AllowedExtensions)}.");
            }

            if (file.Length == 0 || file.Length > MaxFileSizeInMb * 1024 * 1024)
            {
                return Error.ValueInvalid("File", $"It must not be empty or bigger than {MaxFileSizeInMb} MB.");
            }

            if (fileName!.Length > 255)
            {
                return Error.ValueInvalid("File", "Its name is too long.");
            }

            var storedName = await fileStorage.SaveAsync(file, extension);
            submission.Items.Add(new SubmissionItem { Type = ItemType.File, Url = storedName, FileName = fileName });
        }

        task.Status = TaskStatus.Submitted;
        await submissions.AddAsync(submission);
        await notifications.SendAsync(
            task.Milestone.Project.Team!.MentorId!.Value,
            $"{task.Assignee.Application.Student.User.FullName} submitted version {submission.VersionNo} of '{task.Title}'.");
        await unitOfWork.SaveChangesAsync();

        return ToResponse(submission);
    }

    /// <summary>All the versions of a task's work with the mentor's reviews, the newest first.</summary>
    public async Task<Result<List<SubmissionResponse>>> GetHistoryAsync(int taskId)
    {
        var task = await tasks.GetWithDetailsAsync(taskId);
        if (task is null)
        {
            return Error.NotFound("Task", taskId.ToString());
        }

        if (!TeamAccess.CanView(task.Milestone.Project.Team!, currentUser))
        {
            return Error.Forbidden();
        }

        return task.Submissions.OrderByDescending(submission => submission.VersionNo).Select(ToResponse).ToList();
    }

    public async Task<Result<DeliverableFile>> GetFileAsync(int itemId)
    {
        var item = await submissionItems.GetWithTeamAsync(itemId);
        if (item is null || item.Type != ItemType.File)
        {
            return Error.NotFound("File", itemId.ToString());
        }

        if (!TeamAccess.CanView(item.Submission.Task.Milestone.Project.Team!, currentUser))
        {
            return Error.Forbidden();
        }

        var content = fileStorage.Open(item.Url);
        if (content is null)
        {
            return Error.NotFound("File", item.FileName!);
        }

        return new DeliverableFile(content, item.FileName!);
    }

    public async Task<Result<List<SubmissionResponse>>> GetWaitingForReviewAsync()
    {
        var waiting = await submissions.GetWaitingForReviewAsync(currentUser.UserId);

        return waiting.Select(ToResponse).ToList();
    }

    public async Task<Result<SubmissionResponse>> ReviewAsync(int id, ReviewSubmissionRequest request)
    {
        var submission = await submissions.GetWithDetailsAsync(id);
        if (submission is null)
        {
            return Error.NotFound("Submission", id.ToString());
        }

        var task = submission.Task;
        var team = task.Milestone.Project.Team!;
        if (team.MentorId != currentUser.UserId)
        {
            return Error.Forbidden();
        }

        if (submission.Review is not null)
        {
            return Error.BusinessRuleViolation("This version is already reviewed.");
        }

        submission.Review = new Review
        {
            MentorId = currentUser.UserId,
            Decision = request.Decision!.Value,
            Feedback = request.Feedback.Trim(),
            ReviewedAt = DateTime.UtcNow
        };

        task.Status = request.Decision switch
        {
            ReviewDecision.Approved => TaskStatus.Done,
            ReviewDecision.ChangesRequested => TaskStatus.ChangesRequested,
            _ => TaskStatus.Rejected
        };

        // The milestone is completed when no task is still open and at least one was approved.
        var milestone = task.Milestone;
        if (milestone.Tasks.All(item => item.Status is TaskStatus.Done or TaskStatus.Rejected)
            && milestone.Tasks.Any(item => item.Status == TaskStatus.Done))
        {
            milestone.Status = MilestoneStatus.Approved;
        }

        await notifications.SendAsync(
            task.Assignee.Application.StudentId,
            $"The mentor reviewed version {submission.VersionNo} of '{task.Title}': {request.Decision}.");
        await unitOfWork.SaveChangesAsync();

        // Read again to get the mentor's name.
        return ToResponse((await submissions.GetWithDetailsAsync(id))!);
    }

    private static SubmissionResponse ToResponse(Submission submission)
    {
        return new SubmissionResponse(
            submission.Id,
            submission.TaskId,
            submission.Task.Title,
            submission.Task.AcceptanceCriteria,
            submission.Task.Assignee.Application.Student.User.FullName,
            submission.VersionNo,
            submission.ProgressNote,
            submission.IsLate,
            submission.SubmittedAt,
            submission.Items.Select(SubmissionItemResponse.From).ToList(),
            submission.Review is null
                ? null
                : new SubmissionReviewResponse(
                    submission.Review.Decision.ToString(),
                    submission.Review.Feedback,
                    submission.Review.Mentor.User.FullName,
                    submission.Review.ReviewedAt));
    }
}
