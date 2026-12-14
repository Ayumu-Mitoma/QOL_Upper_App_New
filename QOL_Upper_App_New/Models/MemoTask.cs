using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace QOL_Upper_App_New.Models;

// 1. タスクモデル（DB: memo_tasks と完全一致）
public class MemoTask
{
    [Key]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("topicId")]
    public Guid TopicId { get; set; }

    [Required]
    [MaxLength(200)]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    [JsonPropertyName("detail")]
    public string? Detail { get; set; }

    [JsonPropertyName("dueDate")]
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// 0: 未着手 / 1: 進行中 / 2: 完了
    /// </summary>
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("isCompleted")]
    public bool IsCompleted { get; set; }

    [JsonPropertyName("registeredDate")]
    public DateTime RegisteredDate { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}