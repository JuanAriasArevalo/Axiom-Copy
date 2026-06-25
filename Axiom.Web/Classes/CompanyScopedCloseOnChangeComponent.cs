using Axiom.Shared.Models;
using Axiom.Web.Services;
using Microsoft.AspNetCore.Components;
using Radzen;

namespace Axiom.Web.Classes;

public abstract class CompanyScopedCloseOnChangeComponent : AxiomBaseComponent, IDisposable
{
    private bool _closingForCompanyChange;

    private bool _hasCompanySnapshot;
    [Inject] protected Cache Cache { get; set; } = null!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = null!;

    protected long CompanyId { get; private set; }
    protected string CompanyName { get; private set; } = string.Empty;

    protected virtual string HomePath => "/";
    protected virtual string CompanyChangedDialogTitle => "Company changed";
    protected virtual string CompanyChangedOkButtonText => "OK";

    public void Dispose()
    {
        Cache.OnChange -= OnCacheChanged;
        Cache.SelectedCompanyIdChanged -= OnSelectedCompanyIdChanged;
    }

    protected override async Task OnInitializedAsync()
    {
        Cache.OnChange += OnCacheChanged;
        Cache.SelectedCompanyIdChanged += OnSelectedCompanyIdChanged;

        var defaultCompany = Cache.UserInfo?.DefaultCompany;
        if (defaultCompany is not null)
        {
            CaptureCompanySnapshot(defaultCompany);
        }
        else
        {
            CompanyId = 0;
            CompanyName = GetCompanyDisplayName(null);
        }

        await OnCompanyInitializedAsync();
    }

    protected virtual Task OnCompanyInitializedAsync()
    {
        return Task.CompletedTask;
    }

    protected virtual string GetCompanyChangedMessage(string previousCompanyName, string newCompanyName)
    {
        return
            $"The company has been changed from \"{previousCompanyName}\" to \"{newCompanyName}\". This page will be closed.";
    }

    private void OnSelectedCompanyIdChanged(long? companyId)
    {
        _ = InvokeAsync(() => HandleSelectedCompanyChangedAsync(companyId));
    }

    private void OnCacheChanged()
    {
        OnSelectedCompanyIdChanged(Cache.UserInfo?.DefaultCompany?.Id);
    }

    private async Task HandleSelectedCompanyChangedAsync(long? companyId)
    {
        var newCompany = GetCompany(companyId);

        if (!_hasCompanySnapshot)
        {
            CaptureCompanySnapshot(newCompany, companyId);
            await OnCompanyInitializedAsync();
            return;
        }

        var newCompanyId = newCompany?.Id ?? companyId ?? 0;
        if (CompanyId == newCompanyId)
            return;

        var previousCompanyName = CompanyName;
        CaptureCompanySnapshot(newCompany, newCompanyId);

        if (_closingForCompanyChange)
            return;

        _closingForCompanyChange = true;

        await DialogSvc.Alert(
            GetCompanyChangedMessage(previousCompanyName, CompanyName),
            CompanyChangedDialogTitle,
            new AlertOptions { OkButtonText = CompanyChangedOkButtonText });

        NavigationManager.NavigateTo(HomePath);
    }

    private LookupDto? GetCompany(long? companyId)
    {
        var defaultCompany = Cache.UserInfo?.DefaultCompany;
        if (defaultCompany?.Id == companyId)
            return defaultCompany;

        return Cache.Companies.FirstOrDefault(company => company.Id == companyId);
    }

    private void CaptureCompanySnapshot(LookupDto? company, long? fallbackCompanyId = null)
    {
        CompanyId = company?.Id ?? fallbackCompanyId ?? 0;
        CompanyName = GetCompanyDisplayName(company);
        _hasCompanySnapshot = true;
    }

    private static string GetCompanyDisplayName(LookupDto? company)
    {
        if (company is null)
            return "No company";

        if (!string.IsNullOrWhiteSpace(company.Description))
            return company.Description;

        if (!string.IsNullOrWhiteSpace(company.Code))
            return company.Code;

        return company.Id?.ToString() ?? "No company";
    }
}