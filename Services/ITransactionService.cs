using ExpenseTracker.Api.DTOs;

namespace ExpenseTracker.Api.Services;

public interface ITransactionService
{
    Task<IEnumerable<TransactionResponse>> GetTransactionsAsync(int? month, int? categoryId, int page = 1, int pageSize = 10);
    Task<TransactionResponse> CreateTransactionAsync(CreateTransactionRequest request);
    Task<TransactionResponse?> UpdateTransactionAsync(int id ,UpdateTransactionRequest request);
    Task<TransactionResponse?> DeleteTransactionAsync(int id);

}
