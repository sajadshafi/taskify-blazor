using System.Net.Http.Json;
using System.Text.Json;
using Taskify.Web.Models;

namespace Taskify.Web.Services;

public class ProjectsApiService : IProjectsApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public ProjectsApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task<Result<ProjectSummaryDto>?> GetProjectsAsync(GetProjectsRequest request)
    {
        var queryParams = new List<string>();

        if (!string.IsNullOrWhiteSpace(request.SearchText))
            queryParams.Add($"searchText={Uri.EscapeDataString(request.SearchText)}");

        queryParams.Add($"pageNumber={request.PageNumber}");
        queryParams.Add($"pageSize={request.PageSize}");

        if (!string.IsNullOrWhiteSpace(request.Status))
            queryParams.Add($"status={Uri.EscapeDataString(request.Status)}");

        if (!string.IsNullOrWhiteSpace(request.SortByColumn))
            queryParams.Add($"sortFilter.sortByColumn={Uri.EscapeDataString(request.SortByColumn)}");

        if (!string.IsNullOrWhiteSpace(request.SortDirection))
            queryParams.Add($"sortFilter.sortDirection={Uri.EscapeDataString(request.SortDirection)}");

        if (request.StartDateFrom.HasValue)
            queryParams.Add($"startDateFrom={request.StartDateFrom.Value:yyyy-MM-ddTHH:mm:ss}");

        if (request.StartDateTo.HasValue)
            queryParams.Add($"startDateTo={request.StartDateTo.Value:yyyy-MM-ddTHH:mm:ss}");

        if (request.EndDateFrom.HasValue)
            queryParams.Add($"endDateFrom={request.EndDateFrom.Value:yyyy-MM-ddTHH:mm:ss}");

        if (request.EndDateTo.HasValue)
            queryParams.Add($"endDateTo={request.EndDateTo.Value:yyyy-MM-ddTHH:mm:ss}");

        var query = string.Join("&", queryParams);
        var url = $"api/projects?{query}";

        var response = await _httpClient.GetAsync(url);
        return null;
    }

    public async Task<Result<ProjectDto>?> GetProjectAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"api/projects/{id}");
        return null;
    }

    public async Task<Result<ProjectDto>?> CreateProjectAsync(CreateProjectRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/projects", request, _jsonOptions);
        return null;
    }

    public async Task<Result<ProjectDto>?> UpdateProjectAsync(Guid id, UpdateProjectRequest request)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/projects/{id}", request, _jsonOptions);
        return null;
    }

    public async Task<Result?> DeleteProjectAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"api/projects/{id}");
        return null;
    }
}