using AutoMapper;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Api.Controllers;

public class AccountPeriodBalancesController : GenericController<AccountPeriodBalance, AccountPeriodBalanceDto>
{
    public AccountPeriodBalancesController(IAccountPeriodBalanceRepository repository, IMapper mapper) : base(repository, mapper)
    {
    }
}
