using SkillBridge.Domain.Enums;

namespace SkillBridge.Application.Features.Submissions.DTOs;

public record ReviewSubmissionRequest(ReviewDecision? Decision, string Feedback);
