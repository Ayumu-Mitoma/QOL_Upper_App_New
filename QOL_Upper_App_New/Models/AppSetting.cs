using System.ComponentModel.DataAnnotations;

namespace QOL_Upper_App_New.Models;

public class AppSetting
{
    [Key]
    public int Id { get; set; } = 1;

    public string Theme { get; set; } = "green";

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}