using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Abstractions.Security;
using SkillBridge.Application.Features.Students.DTOs;
using SkillBridge.Domain.Entities.Accounts;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Students.Services;

public class StudentProfileService(
    IStudentRepository students,
    ISkillRepository skills,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<StudentProfileResponse>> GetAsync()
    {
        return ToResponse(await GetStudentAsync());
    }

    public async Task<Result<StudentProfileResponse>> UpdateAsync(UpdateProfileRequest request)
    {
        var student = await GetStudentAsync();

        student.Major = request.Major?.Trim();
        student.Phone = request.Phone?.Trim();
        student.Interests = request.Interests?.Trim();
        student.AvailableFrom = request.AvailableFrom;
        student.AvailableTo = request.AvailableTo;
        student.WeeklyHours = request.WeeklyHours;
        await unitOfWork.SaveChangesAsync();

        return ToResponse(student);
    }

    /// <summary>Adds the skill, or changes its level when the student already has it.</summary>
    public async Task<Result<StudentProfileResponse>> SaveSkillAsync(int skillId, StudentSkillRequest request)
    {
        var student = await GetStudentAsync();
        var studentSkill = student.StudentSkills.FirstOrDefault(item => item.SkillId == skillId);

        if (studentSkill is null)
        {
            var skill = await skills.GetByIdAsync(skillId);
            if (skill is null)
            {
                return Error.NotFound("Skill", skillId.ToString());
            }

            studentSkill = new StudentSkill { Skill = skill };
            student.StudentSkills.Add(studentSkill);
        }

        studentSkill.Level = request.Level!.Value;
        await unitOfWork.SaveChangesAsync();

        return ToResponse(student);
    }

    public async Task<Result<StudentProfileResponse>> DeleteSkillAsync(int skillId)
    {
        var student = await GetStudentAsync();
        var studentSkill = student.StudentSkills.FirstOrDefault(item => item.SkillId == skillId);
        if (studentSkill is null)
        {
            return Error.NotFound("Skill", skillId.ToString());
        }

        student.StudentSkills.Remove(studentSkill);
        await unitOfWork.SaveChangesAsync();

        return ToResponse(student);
    }

    public async Task<Result<StudentProfileResponse>> AddEvidenceAsync(int skillId, EvidenceRequest request)
    {
        var student = await GetStudentAsync();
        var studentSkill = student.StudentSkills.FirstOrDefault(item => item.SkillId == skillId);
        if (studentSkill is null)
        {
            return Error.NotFound("Skill", skillId.ToString());
        }

        studentSkill.SkillEvidences.Add(new SkillEvidence { Title = request.Title.Trim(), Url = request.Url.Trim() });
        await unitOfWork.SaveChangesAsync();

        return ToResponse(student);
    }

    public async Task<Result<StudentProfileResponse>> UpdateEvidenceAsync(int evidenceId, EvidenceRequest request)
    {
        var student = await GetStudentAsync();
        var evidence = student.StudentSkills.SelectMany(item => item.SkillEvidences).FirstOrDefault(item => item.Id == evidenceId);
        if (evidence is null)
        {
            return Error.NotFound("Evidence", evidenceId.ToString());
        }

        evidence.Title = request.Title.Trim();
        evidence.Url = request.Url.Trim();
        await unitOfWork.SaveChangesAsync();

        return ToResponse(student);
    }

    public async Task<Result<StudentProfileResponse>> DeleteEvidenceAsync(int evidenceId)
    {
        var student = await GetStudentAsync();
        var evidence = student.StudentSkills.SelectMany(item => item.SkillEvidences).FirstOrDefault(item => item.Id == evidenceId);
        if (evidence is null)
        {
            return Error.NotFound("Evidence", evidenceId.ToString());
        }

        evidence.StudentSkill.SkillEvidences.Remove(evidence);
        await unitOfWork.SaveChangesAsync();

        return ToResponse(student);
    }

    public async Task<Result<StudentProfileResponse>> AddPriorProjectAsync(PriorProjectRequest request)
    {
        var usedSkills = await skills.GetByIdsAsync(request.SkillIds);
        if (usedSkills.Count != request.SkillIds.Distinct().Count())
        {
            return Error.ValueInvalid("SkillIds", "One of the skills does not exist.");
        }

        var student = await GetStudentAsync();
        student.PriorProjects.Add(new PriorProject
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Skills = usedSkills
        });
        await unitOfWork.SaveChangesAsync();

        return ToResponse(student);
    }

    public async Task<Result<StudentProfileResponse>> UpdatePriorProjectAsync(int priorProjectId, PriorProjectRequest request)
    {
        var usedSkills = await skills.GetByIdsAsync(request.SkillIds);
        if (usedSkills.Count != request.SkillIds.Distinct().Count())
        {
            return Error.ValueInvalid("SkillIds", "One of the skills does not exist.");
        }

        var student = await GetStudentAsync();
        var priorProject = student.PriorProjects.FirstOrDefault(item => item.Id == priorProjectId);
        if (priorProject is null)
        {
            return Error.NotFound("PriorProject", priorProjectId.ToString());
        }

        priorProject.Title = request.Title.Trim();
        priorProject.Description = request.Description?.Trim();
        priorProject.Skills = usedSkills;
        await unitOfWork.SaveChangesAsync();

        return ToResponse(student);
    }

    public async Task<Result<StudentProfileResponse>> DeletePriorProjectAsync(int priorProjectId)
    {
        var student = await GetStudentAsync();
        var priorProject = student.PriorProjects.FirstOrDefault(item => item.Id == priorProjectId);
        if (priorProject is null)
        {
            return Error.NotFound("PriorProject", priorProjectId.ToString());
        }

        student.PriorProjects.Remove(priorProject);
        await unitOfWork.SaveChangesAsync();

        return ToResponse(student);
    }

    // The endpoints are for students only, so the logged-in user always has a student profile.
    private async Task<Student> GetStudentAsync()
    {
        return (await students.GetWithProfileAsync(currentUser.UserId))!;
    }

    private static StudentProfileResponse ToResponse(Student student)
    {
        return new StudentProfileResponse(
            student.UserId,
            student.User.FullName,
            student.User.Email,
            student.Phone,
            student.UniversityNumber,
            student.Major,
            student.Interests,
            student.AvailableFrom,
            student.AvailableTo,
            student.WeeklyHours,
            student.StudentSkills.Select(StudentSkillResponse.From).ToList(),
            student.PriorProjects.Select(PriorProjectResponse.From).ToList());
    }
}
