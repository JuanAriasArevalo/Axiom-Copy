using Axiom.Database.Data;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace Axiom.Repository.Repositories;

public class AccountingPeriodRepository(AxiomDbContext context)
    : Repository<AccountingPeriod>(context), IAccountingPeriodRepository
{
    public async Task<List<AccountingPeriodsDto>> GetDtosByCompanyId(long companyId, int fiscalYear = 0)
    {
        if (fiscalYear == 0)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            fiscalYear = (await Context.AccountingPeriods
                    .FirstOrDefaultAsync(r => r.CompanyId == companyId &&
                                              r.StartDate <= today &&
                                              r.EndDate >= today))?
                .FiscalYear ?? 0;
        }

        var periods = await (
                from period in Context.AccountingPeriods
                where period.CompanyId == companyId && (fiscalYear == 0 || period.FiscalYear == fiscalYear)
                join closedByUser in Context.Users
                    on period.ClosedByUserId equals closedByUser.Id into closedByUsers
                from closedByUser in closedByUsers.DefaultIfEmpty()
                orderby period.PeriodNumber
                select new AccountingPeriodsDto
                {
                    Id = period.Id,
                    CompanyId = period.CompanyId,
                    FiscalYear = period.FiscalYear,
                    PeriodNumber = period.PeriodNumber,
                    PeriodName = period.PeriodName,
                    StartDate = period.StartDate,
                    EndDate = period.EndDate,
                    Status = period.Status,
                    IsAdjustment = period.IsAdjustment,
                    ClosedAt = period.ClosedAt,
                    ClosedByUserId = period.ClosedByUserId,
                    ClosedByUserFullName = closedByUser == null ? null : closedByUser.FullName,
                    CreatedAt = period.CreatedAt,
                    CreatedById = period.CreatedById,
                    ModifiedAt = period.ModifiedAt,
                    ModifiedById = period.ModifiedById
                })
            .ToListAsync();

        return periods;
    }
}