using SkillBridge.Domain.Entities.Delivery;

namespace SkillBridge.Application.Abstractions.Repositories;

public interface ISubmissionRepository : IGenericRepository<Submission>
{
    Task<Submission?> GetWithDetailsAsync(int id);
    Task<List<Submission>> GetWaitingForReviewAsync(int mentorId);
}
