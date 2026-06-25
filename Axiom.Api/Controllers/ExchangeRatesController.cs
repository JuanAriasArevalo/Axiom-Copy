using AutoMapper;
using Axiom.Api.Services;
using Axiom.Database.Entities;
using Axiom.Repository.Interfaces;
using Axiom.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace Axiom.Api.Controllers;

public class ExchangeRatesController : GenericController<ExchangeRate, ExchangeRateDto>
{
    private readonly IExchangeRateRepository exchangeRateRepository;
    private readonly IExternalExhangeRates externalExhangeRates;

    public ExchangeRatesController(
        IExchangeRateRepository repository,
        IMapper mapper,
        IExternalExhangeRates externalExhangeRates)
        : base(repository, mapper)
    {
        exchangeRateRepository = repository;
        this.externalExhangeRates = externalExhangeRates;
    }

    [HttpGet("{companyId:long}/{sourceCurrencyCode:length(3)}/{targetCurrencyCode:length(3)}")]
    public async Task<ActionResult<decimal>> GetExchangeRate(
        long companyId,
        string sourceCurrencyCode,
        string targetCurrencyCode,
        CancellationToken cancellationToken,
        [FromServices] ICompanyAccessService companyAccessService)
    {
        if (!await companyAccessService.CanAccessAsync(User, new ExchangeRate { CompanyId = companyId }))
            return Forbid();

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var rate = await exchangeRateRepository.GetRateAsync(
            companyId,
            sourceCurrencyCode,
            targetCurrencyCode,
            today,
            cancellationToken);

        if (rate.HasValue) return Ok(rate.Value);

        await externalExhangeRates.PublicExhangeRate(companyId, sourceCurrencyCode, cancellationToken);

        rate = await exchangeRateRepository.GetRateAsync(
            companyId,
            sourceCurrencyCode,
            targetCurrencyCode,
            today,
            cancellationToken);

        if (!rate.HasValue)
            throw new InvalidOperationException(
                $"Exchange rate from '{sourceCurrencyCode}' to '{targetCurrencyCode}' was not found for {today:yyyy-MM-dd}.");

        return Ok(rate.Value);
    }
}