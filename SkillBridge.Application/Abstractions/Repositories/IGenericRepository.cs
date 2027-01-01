using System.Linq.Expressions;

namespace SkillBridge.Application.Abstractions.Repositories;

/// <summary>The queries that every repository has.</summary>
public interface IGenericRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(int id);
    Task<List<TEntity>> GetAllAsync();
    Task AddAsync(TEntity entity);
    void Remove(TEntity entity);
    Task<bool> ExistsByAsync(Expression<Func<TEntity, bool>> predicate);
}
