using SkillBridge.Application.Abstractions;
using SkillBridge.Application.Abstractions.Repositories;
using SkillBridge.Application.Features.Skills.DTOs;
using SkillBridge.Domain.Entities.Portfolio;
using SkillBridge.Domain.Primitives;

namespace SkillBridge.Application.Features.Skills.Services;

public class SkillService(ISkillRepository skills, IUnitOfWork unitOfWork)
{
    public async Task<Result<List<SkillResponse>>> GetAllAsync()
    {
        var all = await skills.GetAllAsync();

        return all.OrderBy(skill => skill.Name).Select(SkillResponse.From).ToList();
    }

    public async Task<Result<SkillResponse>> GetByIdAsync(int id)
    {
        var skill = await skills.GetByIdAsync(id);
        if (skill is null)
        {
            return Error.NotFound("Skill", id.ToString());
        }

        return SkillResponse.From(skill);
    }

    public async Task<Result<SkillResponse>> CreateAsync(SkillRequest request)
    {
        var name = request.Name.Trim();
        if (await skills.ExistsByAsync(skill => skill.Name == name))
        {
            return Error.ValueAlreadyExists("Name", name);
        }

        var skill = new Skill
        {
            Name = name,
            Category = request.Category?.Trim()
        };

        await skills.AddAsync(skill);
        await unitOfWork.SaveChangesAsync();

        return SkillResponse.From(skill);
    }

    public async Task<Result<SkillResponse>> UpdateAsync(int id, SkillRequest request)
    {
        var skill = await skills.GetByIdAsync(id);
        if (skill is null)
        {
            return Error.NotFound("Skill", id.ToString());
        }

        var name = request.Name.Trim();
        if (await skills.ExistsByAsync(item => item.Name == name && item.Id != id))
        {
            return Error.ValueAlreadyExists("Name", name);
        }

        skill.Name = name;
        skill.Category = request.Category?.Trim();
        await unitOfWork.SaveChangesAsync();

        return SkillResponse.From(skill);
    }


    // skills have a lot of dependencies , we should not delete it , or we may make it a soft delete 
    //public async Task<Result<SkillResponse>> DeleteAsync(int id)
    //{
    //    var skill = await skills.GetByIdAsync(id);
    //    if (skill is null)
    //    {
    //        return Error.NotFound("Skill", id.ToString());
    //    }

    //    var response = SkillResponse.From(skill);
    //    skills.Remove(skill);
    //    await unitOfWork.SaveChangesAsync();

    //    return response;
    //}
}
