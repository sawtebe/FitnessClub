using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
namespace FitnessClub.Data;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly DbSet<T> _set;
    public Repository(DbContext ctx) => _set = ctx.Set<T>();

    public List<T> GetAll(params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> q = _set;
        foreach (var i in includes) q = q.Include(i);
        return q.ToList();
    }
    public void Add(T entity) => _set.Add(entity);
    public void Remove(T entity) => _set.Remove(entity);
}
