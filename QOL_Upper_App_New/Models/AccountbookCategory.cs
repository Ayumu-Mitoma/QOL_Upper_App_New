namespace QOL_Upper_App_New.Models
{
    public class AccountbookCategory
    {
        //ID
        public int Id { get; set; }
        //分類名
        public string Name { get; set; } = string.Empty;
        //分類の種類
        public int Type { get; set; }
        //ソートオーダー
        public int SortOrder { get; set; }
    }
}
