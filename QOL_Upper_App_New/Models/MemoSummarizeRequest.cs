namespace QOL_Upper_App_New.Models;

public class MemoSummarizeRequest
{
    public Guid TopicId { get; set; }

    /// <summary>
    /// 要約対象としてチェックされたメモのID一覧
    /// </summary>
    public List<Guid> SelectedNoteIds { get; set; } = new();

    /// <summary>
    /// まとめてほしい項目一覧（例: "現状の要約", "今後の課題"）
    /// </summary>
    public List<string> Sections { get; set; } = new();

    /// <summary>
    /// トピックの基本カスタム指示
    /// </summary>
    public string? CustomInstruction { get; set; }

    /// <summary>
    /// 今回だけ追加する自由指示（任意）
    /// </summary>
    public string? ExtraPrompt { get; set; }

    /// <summary>
    /// 既存のAIまとめメモの内容も引き継いで統合するか
    /// </summary>
    public bool IncludeExistingSummary { get; set; } = true;
}