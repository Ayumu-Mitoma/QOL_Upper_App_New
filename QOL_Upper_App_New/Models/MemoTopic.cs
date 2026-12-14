using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace QOL_Upper_App_New.Models;

public class MemoTopic
{
    [Key]
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    [JsonPropertyName("customInstruction")]
    public string? CustomInstruction { get; set; }

    [MaxLength(1000)]
    [JsonPropertyName("selectedSections")]
    public string SelectedSections { get; set; } = "現状の要約,今後の課題,アクションリスト";

    [JsonPropertyName("sortOrder")]
    public int SortOrder { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}