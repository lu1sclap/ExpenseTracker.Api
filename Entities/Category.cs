namespace ExpenseTracker.Api.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // 例如：餐飲、交通、娛樂
    public string Type { get; set; } = "Expense";    // "Expense" (支出) 或 "Income" (收入)

    // 導覽屬性 (Navigation Property)：一個分類下有多筆交易
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
