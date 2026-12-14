using System.Net.Http.Json;
using QOL_Upper_App_New.Models;

namespace QOL_Upper_App_New.Services;

public class MemoClientService
{
    private readonly HttpClient _http;

    public MemoClientService(HttpClient http)
    {
        _http = http;
    }

    // ==========================================
    // 1. トピック操作
    // ==========================================
    public async Task<List<MemoTopic>> GetTopicsAsync()
        => await _http.GetFromJsonAsync<List<MemoTopic>>("api/memo/topics") ?? new();

    public async Task<MemoTopic?> AddTopicAsync(MemoTopic topic)
    {
        var res = await _http.PostAsJsonAsync("api/memo/topics", topic);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<MemoTopic>() : null;
    }

    public async Task<bool> UpdateTopicAsync(MemoTopic topic)
    {
        var res = await _http.PutAsJsonAsync($"api/memo/topics/{topic.Id}", topic);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTopicAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"api/memo/topics/{id}");
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> ReorderTopicsAsync(List<Guid> orderedTopicIds)
    {
        var res = await _http.PutAsJsonAsync("api/memo/topics/reorder", orderedTopicIds);
        return res.IsSuccessStatusCode;
    }

    // ==========================================
    // 2. ノート操作
    // ==========================================
    public async Task<List<MemoNote>> GetNotesAsync(Guid topicId)
        => await _http.GetFromJsonAsync<List<MemoNote>>($"api/memo/topics/{topicId}/notes") ?? new();

    public async Task<MemoNote?> AddNoteAsync(MemoNote note)
    {
        var res = await _http.PostAsJsonAsync("api/memo/notes", note);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<MemoNote>() : null;
    }

    public async Task<bool> UpdateNoteAsync(MemoNote note)
    {
        var res = await _http.PutAsJsonAsync($"api/memo/notes/{note.Id}", note);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteNoteAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"api/memo/notes/{id}");
        return res.IsSuccessStatusCode;
    }

    // ==========================================
    // 3. タスク操作
    // ==========================================
    public async Task<List<MemoTask>> GetTasksAsync(Guid topicId)
        => await _http.GetFromJsonAsync<List<MemoTask>>($"api/memo/topics/{topicId}/tasks") ?? new();

    public async Task<MemoTask?> AddTaskAsync(MemoTask task)
    {
        var res = await _http.PostAsJsonAsync("api/memo/tasks", task);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<MemoTask>() : null;
    }

    public async Task<bool> AddTasksBulkAsync(List<MemoTask> tasks)
    {
        if (tasks.Count == 0) return true;
        var res = await _http.PostAsJsonAsync("api/memo/tasks/bulk", tasks);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateTaskAsync(MemoTask task)
    {
        var res = await _http.PutAsJsonAsync($"api/memo/tasks/{task.Id}", task);
        return res.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteTaskAsync(Guid id)
    {
        var res = await _http.DeleteAsync($"api/memo/tasks/{id}");
        return res.IsSuccessStatusCode;
    }

    // ==========================================
    // 4. Gemini API（要約＋タスク抽出 / まとめベース相談）
    // ==========================================
    public async Task<(MemoSummarizeResponse? Result, string? Error)> SummarizeAsync(MemoSummarizeRequest request)
    {
        var res = await _http.PostAsJsonAsync("api/memo/summarize", request);
        if (res.IsSuccessStatusCode)
        {
            var data = await res.Content.ReadFromJsonAsync<MemoSummarizeResponse>();
            return (data, null);
        }
        var err = await res.Content.ReadAsStringAsync();
        return (null, string.IsNullOrWhiteSpace(err) ? "要約の生成に失敗しました。" : err);
    }

    public async Task<(string? Reply, string? Error)> ChatAsync(MemoChatRequest request)
    {
        var res = await _http.PostAsJsonAsync("api/memo/chat", request);
        if (res.IsSuccessStatusCode)
        {
            var data = await res.Content.ReadFromJsonAsync<MemoChatResponse>();
            return (data?.Reply, null);
        }
        var err = await res.Content.ReadAsStringAsync();
        return (null, string.IsNullOrWhiteSpace(err) ? "チャットの応答取得に失敗しました。" : err);
    }
}