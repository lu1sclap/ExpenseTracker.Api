namespace ExpenseTracker.Api.DTOs;

// 新增消費紀錄
public record CreateTransactionRequest(decimal Amount, DateTime Date, string? Note, int CategoryId);

// 修改消費紀錄
public record UpdateTransactionRequest(decimal Amount, DateTime Date, string? Note, int CategoryId);

// 回傳給前端看
public record TransactionResponse(int Id, decimal Amount, DateTime Date, string? Note, int CategoryId, string CategoryName);


