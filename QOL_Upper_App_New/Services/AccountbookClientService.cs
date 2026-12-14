using System.Net.Http.Json;
using QOL_Upper_App_New.Models;

namespace QOL_Upper_App_New.Services;
public class AccountbookClientService
{
    private readonly HttpClient _http;

    public AccountbookClientService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<AccountbookCategory>> GetCategoriesAsync()
        => await _http.GetFromJsonAsync<List<AccountbookCategory>>("api/accountbook/categories") ?? new();

    public async Task<List<AccountbookExpense>> GetExpensesAsync(int year, int month)
        => await _http.GetFromJsonAsync<List<AccountbookExpense>>($"api/accountbook/expenses?year={year}&month={month}") ?? new();

    public async Task<bool> AddExpenseAsync(AccountbookExpense expense)
    {
        var res = await _http.PostAsJsonAsync("api/accountbook/expenses", expense);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteExpenseAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"api/accountbook/expenses/{id}");
        return res.IsSuccessStatusCode;
    }

    public async Task<List<AccountbookIncome>> GetIncomesAsync(int year, int month)
        => await _http.GetFromJsonAsync<List<AccountbookIncome>>($"api/accountbook/incomes?year={year}&month={month}") ?? new();

    public async Task<bool> AddIncomeAsync(AccountbookIncome income)
    {
        var res = await _http.PostAsJsonAsync("api/accountbook/incomes", income);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteIncomeAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"api/accountbook/incomes/{id}");
        return res.IsSuccessStatusCode;
    }

    public async Task<(bool Success, string? ErrorMessage)> AddCategoryAsync(AccountbookCategory category)
    {
        var res = await _http.PostAsJsonAsync("api/accountbook/categories", category);
        if (res.IsSuccessStatusCode) return (true, null);
        var msg = await res.Content.ReadAsStringAsync();
        return (false, string.IsNullOrWhiteSpace(msg) ? "追加に失敗しました。" : msg);
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteCategoryAsync(int id)
    {
        var res = await _http.DeleteAsync($"api/accountbook/categories/{id}");
        if (res.IsSuccessStatusCode) return (true, null);
        var msg = await res.Content.ReadAsStringAsync();
        return (false, string.IsNullOrWhiteSpace(msg) ? "削除に失敗しました。" : msg);
    }

    public async Task<bool> ReorderCategoriesAsync(List<int> orderedCategoryIds)
    {
        var res = await _http.PutAsJsonAsync("api/accountbook/categories/reorder", orderedCategoryIds);
        return res.IsSuccessStatusCode;
    }

}
