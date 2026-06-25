using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.Web.Services;

public sealed class Cache(
    ICountryDataService countryService,
    ICompanyDataService companyService,
    IApplicationUserDataService userService): IDisposable
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public event Action? OnChange;
    
    #region Title
    
    private string? _title = string.Empty;

    public void SetTitle(string title)
    {
        _title = title;
        NotifyStateChanged();
    }
    
    private string? GetTitle()
    {
        return _title;
    }
    
    #endregion
    
    #region User

    private UserInfoDto? _userInfo;
    public UserInfoDto? UserInfo => _userInfo;
    
    public async Task<UserInfoDto?> GetUserInfo(string userEmail)
    {
        if (_userInfo is not null) 
            return _userInfo;
        
        _userInfo = await userService.GetUserInfo(userEmail);
        NotifyStateChanged();

        return _userInfo;
    }
    
    public void SetDefaultCompany(LookupDto? defaultCompany)
    {
        if(_userInfo is null)
            return;
        
        _userInfo.DefaultCompany = defaultCompany;
    
        SelectedCompanyIdChanged?.Invoke(defaultCompany?.Id);
        
        NotifyStateChanged();
    }
    
    public event Action<long?>? SelectedCompanyIdChanged;

    public async Task<bool> SetDefaultCompanyAsync(LookupDto defaultCompany)
    {
        var updated = await userService.SetDefaultCompany(defaultCompany.Id!.Value);
        if (!updated)
            return false;

        SetDefaultCompany(defaultCompany);
        return true;
    }
    
    #endregion

    #region Companies

    private List<LookupDto> _companies = [];
    public IReadOnlyList<LookupDto> Companies => _companies;

    public async Task<List<LookupDto>> GetCompanies()
    {
        if (_companies.Count > 0)
            return _companies;

        await _semaphore.WaitAsync();
        try
        {
            if (_companies.Count == 0)
            {
                var companies = await companyService.GetByUserAsync();
                _companies =
                [
                    ..companies
                        .OrderBy(company => company.Name)
                        .Select(company => new LookupDto
                        {
                            Id = company.Id,
                            Code = company.Code,
                            Description = string.IsNullOrWhiteSpace(company.Code)
                                ? company.Name
                                : $"{company.Code} - {company.Name}"
                        })
                ];
            }
        }
        finally
        {
            _semaphore.Release();
        }

        return _companies;
    }

    #endregion

    #region Countries

    private List<CountryDto> _countries = [];
    
    public async Task<List<CountryDto>> GetCountries()
    {
        if (_countries.Count > 0)
            return _countries;

        await _semaphore.WaitAsync();
        try
        {
            if (_countries.Count == 0)
                _countries = [..await countryService.GetAllAsync()];
        }
        finally
        {
            _semaphore.Release();
        }
        
        return _countries;
    }

    #endregion
    
    private void NotifyStateChanged()
    {
        OnChange?.Invoke();
    }
    
    #region Selected Company
    
    private int? _selectedCompanyId;
    public int? SelectedCompanyId => _selectedCompanyId;
    
    public void SetSelectedCompanyId(int? companyId)
    {
        if (_selectedCompanyId == companyId) 
            return;
        
        _selectedCompanyId = companyId;
        
        SelectedCompanyIdChanged?.Invoke(companyId);
    }
    
    #endregion
    
    public void Dispose()
    {
        _semaphore.Dispose();
    }
}
