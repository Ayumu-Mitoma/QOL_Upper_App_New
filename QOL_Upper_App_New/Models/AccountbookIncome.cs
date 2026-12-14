using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QOL_Upper_App_New.Models;

public class AccountbookIncome
{
    public Guid Id { get; set; } = Guid.NewGuid();

    //カテゴリID
    [Range(1, int.MaxValue, ErrorMessage = "カテゴリを選択してください")]
    public int CategoryId { get; set; }

    //金額
    [Range(1, 100000000, ErrorMessage = "金額は1円以上で入力してください")]
    public int Amount { get; set; }

    //入力日
    public DateTime TargetDate { get; set; } = DateTime.Today;

    //メモ
    [MaxLength(200, ErrorMessage = "メモは200文字以内で入力してください")]
    public string? Memo { get; set; }

    //作成日時
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // 画面表示用の補助プロパティ（DBのカラムには作らない指定）
    [NotMapped]
    public string? CategoryName { get; set; }
}
