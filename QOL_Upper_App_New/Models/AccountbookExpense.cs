using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QOL_Upper_App_New.Models;

public class AccountbookExpense
{
    [Key]
    public Guid Id { get; set; }

    public int CategoryId { get; set; }

    [NotMapped]
    public string CategoryName { get; set; } = string.Empty;

    public int Amount { get; set; }

    public DateTime TargetDate { get; set; }

    public string? Memo { get; set; }

    public bool IsFixed { get; set; }

    public DateTime CreatedAt { get; set; }
}