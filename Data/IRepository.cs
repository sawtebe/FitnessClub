using System.Linq.Expressions;
namespace FitnessClub.Data;

// Паттерн Repository
public interface IRepository<T> where T : class
{
    List<T> GetAll(params Expression<Func<T, object>>[] includes);
    void Add(T entity);
    void Remove(T entity);
}
