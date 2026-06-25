using Axiom.Database.Entities;

namespace Axiom.Repository.Interfaces;

public interface ICompanyRepository : IRepository<Company>
{
    Task<IEnumerable<Company>> GetCompaniesByUser(long userId);
    
}
