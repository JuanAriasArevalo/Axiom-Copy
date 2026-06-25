using System.Net;
using System.Net.Http.Json;
using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class ApplicationUserDataService(HttpClient httpClient)
    : DataService<ApplicationUserDto>(httpClient, "api/applicationusers"), IApplicationUserDataService
{
    public async Task<UserInfoDto?> GetUserInfo(string userEmail)
    {
        return await _httpClient.GetFromJsonAsync<UserInfoDto>(
            $"{_controllerName}/getUserInfo/{Uri.EscapeDataString(userEmail)}");
    }

    public async Task<bool> SetDefaultCompany(long companyId)
    {
        var response = await _httpClient.PostAsync($"{_controllerName}/setDefaultCompany/{companyId}", null);
        response.EnsureSuccessStatusCode();

        if (response.StatusCode == HttpStatusCode.NoContent)
            return true;

        return await response.Content.ReadFromJsonAsync<bool>();
    }
}
