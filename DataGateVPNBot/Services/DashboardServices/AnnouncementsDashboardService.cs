using System.Security.Authentication;
using DataGateVPNBot.Services.Http;
using DataGateMonitor.SharedModels.DataGateMonitor.Announcements.Requests;
using DataGateMonitor.SharedModels.DataGateMonitor.Announcements.Responses.Dto;
using DataGateMonitor.SharedModels.Responses;

namespace DataGateVPNBot.Services.DashboardServices;

public class AnnouncementsDashboardService(
    IHttpRequestService httpRequestService,
    AuthService authService)
{
    private const string Endpoint = "api/announcements";

    public async Task<AnnouncementDto> CreateAsync(CreateAnnouncementRequest request,
        CancellationToken cancellationToken)
    {
        var response = await httpRequestService.PostAsync<ApiResponse<AnnouncementDto>>(
            Endpoint, request, await GetTokenAsync(), cancellationToken);

        if (response is { Success: true, Data: not null })
            return response.Data;

        throw new InvalidOperationException(string.IsNullOrWhiteSpace(response?.Message)
            ? "Failed to publish the announcement."
            : response.Message);
    }

    /// <returns><c>false</c> when the dashboard did not delete it (for example, no such id).</returns>
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        => await httpRequestService.DeleteAsync($"{Endpoint}/{id}", await GetTokenAsync(), cancellationToken);

    private async Task<string> GetTokenAsync()
    {
        var token = await authService.GetTokenAsync();
        if (string.IsNullOrEmpty(token))
            throw new AuthenticationException("Authentication failed. Failed to obtain a valid token from API.");
        return token;
    }
}
