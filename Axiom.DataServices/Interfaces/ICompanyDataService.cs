using Axiom.Shared.Models;

namespace Axiom.DataServices.Interfaces;

public interface ICompanyDataService : IDataService<CompanyDto>
{
    Task<IEnumerable<CompanyDto>> GetByUserAsync();
}
