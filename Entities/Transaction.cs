namespace ExpenseTracker.Api.Entities;

public class Transaction
{
    public int Id { get; set; }
    public decimal Amount { get; set; }              // 金額 (金額務必用 decimal，避免 float/double 浮點數誤差)
    public DateTime Date { get; set; }               // 消費日期
    public string? Note { get; set; }                // 備註 (可為 null)

    // 外鍵 (Foreign Key)
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
