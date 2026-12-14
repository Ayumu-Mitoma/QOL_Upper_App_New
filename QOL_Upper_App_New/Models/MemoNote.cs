using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace QOL_Upper_App_New.Models;

public class MemoNote
{
    [Key]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("topicId")]
    public Guid TopicId { get; set; }

    [Required]
    [MaxLength(150)]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// false: 自分のメモ / true: AIまとめメモ
    /// </summary>
    [JsonPropertyName("isAiSummary")]
    public bool IsAiSummary { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}