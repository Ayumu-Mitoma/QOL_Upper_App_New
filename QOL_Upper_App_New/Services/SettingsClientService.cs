using System.Net.Http.Json;
using QOL_Upper_App_New.Models;

namespace QOL_Upper_App_New.Services;

public class SettingsClientService
{
    private readonly HttpClient _http;

    public SettingsClientService(HttpClient http)
    {
        _http = http;
    }

    public async Task<AppSetting> GetSettingsAsync()
        => await _http.GetFromJsonAsync<AppSetting>("api/settings") ?? new AppSetting();

    public async Task<bool> UpdateThemeAsync(string theme)
    {
        var res = await _http.PutAsJsonAsync("api/settings/theme", theme);
        return res.IsSuccessStatusCode;
    }
}