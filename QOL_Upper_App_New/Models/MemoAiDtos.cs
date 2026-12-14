using System.ComponentModel.DataAnnotations;

namespace QOL_Upper_App_New.Models;

// 2. Gemini 要約＆タスク抽出のレスポンス用モデル
public class MemoSummarizeResponse
{
    public string SummaryMarkdown { get; set; } = string.Empty;
    public List<ExtractedTaskItem> Tasks { get; set; } = new();
}

public class ExtractedTaskItem
{
    public string Title { get; set; } = string.Empty;
    public string? Detail { get; set; }
    public string? DueDate { get; set; }

    // 画面のプレビューで「このタスクを登録する/しない」を選ぶ用（DBには送らない）
    public bool IsSelected { get; set; } = true;
}

// 3. Gemini 相談チャット用のリクエスト・メッセージ・レスポンスモデル
public class MemoChatMessage
{
    /// <summary>
    /// "user" または "model"
    /// </summary>
    public string Role { get; set; } = "user";
    public string Content { get; set; } = string.Empty;
}

public class MemoChatRequest
{
    public Guid TopicId { get; set; }
    public List<Guid> ExtraNoteIds { get; set; } = new();
    public List<MemoChatMessage> Messages { get; set; } = new();
}

public class MemoChatResponse
{
    public string Reply { get; set; } = string.Empty;
}