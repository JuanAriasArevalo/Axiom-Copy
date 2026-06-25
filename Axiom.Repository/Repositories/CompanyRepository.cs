using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Axiom.Repository.Repositories;

public class CompanyRepository(AxiomDbContext context) : Repository<Company>(context), ICompanyRepository
{
    public async Task<IEnumerable<Company>> GetCompaniesByUser(long userId)
    {
        var results = await Context.UserCompanyRoles
            .Include(i => i.Company)
            .AsNoTracking()
            .Where(x =>
                x.Company != null &&
                x.UserId == userId)
            .Select(role => role.Company!)
            .OrderBy(company => company.Name)
            .ToListAsync();

        return results;
    }
}
