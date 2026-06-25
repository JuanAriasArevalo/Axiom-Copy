using System.Net.Http.Json;
using Axiom.DataServices.Interfaces;
using Axiom.Shared.Models;

namespace Axiom.DataServices.Services;

public class DataService<T> : IDataService<T> where T : BaseDto
{
    protected readonly HttpClient _httpClient;
    protected readonly string _controllerName;

    public DataService(HttpClient httpClient, string controllerName)
    {
        _httpClient = httpClient;
        _controllerName = controllerName;
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<T>>(_controllerName) ?? Enumerable.Empty<T>();
    }

    public virtual async Task<T?> GetByIdAsync(long id)
    {
        return await _httpClient.GetFromJsonAsync<T>($"{_controllerName}/{id}");
    }

    public virtual async Task<T?> AddAsync(T dto)
    {
        var response = await _httpClient.PostAsJsonAsync(_controllerName, dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public virtual async Task UpdateAsync(T dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"{_controllerName}/{dto.Id}", dto);
        response.EnsureSuccessStatusCode();
    }

    public virtual async Task DeleteAsync(long id)
    {
        var response = await _httpClient.DeleteAsync($"{_controllerName}/{id}");
        response.EnsureSuccessStatusCode();
    }
}
