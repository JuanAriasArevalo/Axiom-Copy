using Axiom.Shared.Models;

namespace Axiom.DataServices.Interfaces;

public interface IDataService<T> where T : BaseDto
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(long id);
    Task<T?> AddAsync(T dto);
    Task UpdateAsync(T dto);
    Task DeleteAsync(long id);
}
