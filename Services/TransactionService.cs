using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _context;

    // 透過建構子注入 AppDbContext
    public TransactionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TransactionResponse>> GetTransactionsAsync(int? month, int? categoryId, int page = 1, int pageSize = 10)
    {
        // IQueryable 延遲查詢：組裝好所有 SQL 條件後，最後 ToListAsync() 才會真正去撈資料庫
        var query = _context.Transactions
            .Include(t => t.Category) // 相當於 SQL 的 JOIN Categories
            .AsNoTracking()           // 純讀取不追蹤變更，提升查詢效能
            .AsQueryable();

        if (month.HasValue)
            query = query.Where(t => t.Date.Month == month.Value);

        if (categoryId.HasValue)
            query = query.Where(t => t.CategoryId == categoryId.Value);

        return await query
            .OrderByDescending(t => t.Date)
            .Skip((page - 1) * pageSize) // 分頁跳過筆數
            .Take(pageSize)              // 取得筆數
            .Select(t => new TransactionResponse(
                t.Id, t.Amount, t.Date, t.Note, t.CategoryId, t.Category.Name))
            .ToListAsync();
    }

    public async Task<TransactionResponse> CreateTransactionAsync(CreateTransactionRequest request)
    {
        // 商業邏輯檢查：確認分類存在
        var category = await _context.Categories.FindAsync(request.CategoryId)
            ?? throw new ArgumentException($"找不到 ID 為 {request.CategoryId} 的分類");

        var entity = new Transaction
        {
            Amount = request.Amount,
            Date = request.Date,
            Note = request.Note,
            CategoryId = request.CategoryId
        };

        _context.Transactions.Add(entity);
        await _context.SaveChangesAsync();

        return new TransactionResponse(
            entity.Id, entity.Amount, entity.Date, entity.Note, category.Id, category.Name);
    }

    public async Task<TransactionResponse?> UpdateTransactionAsync(int id, UpdateTransactionRequest request)
    {
        var entity = await _context.Transactions.FindAsync(id);
        if (entity == null)
        {
            return null; 
        }
        var category = await _context.Categories.FindAsync(request.CategoryId)
            ?? throw new ArgumentException($"找不到 ID 為 {request.CategoryId} 的分類");

        entity.Amount = request.Amount;
        entity.Date = request.Date;
        entity.Note = request.Note;
        entity.CategoryId = request.CategoryId;

        await _context.SaveChangesAsync();

        return new TransactionResponse(
            entity.Id, entity.Amount, entity.Date, entity.Note, category.Id, category.Name);
    }

    public async Task<TransactionResponse?> DeleteTransactionAsync(int id)
    {
        var entity = await _context.Transactions
        .Include(t => t.Category)
        .FirstOrDefaultAsync(t => t.Id == id);
        if (entity == null)
        {
            return null;
        }
        _context.Transactions.Remove(entity);
        await _context.SaveChangesAsync();

        return new TransactionResponse(
        entity.Id, entity.Amount, entity.Date, entity.Note, entity.CategoryId, entity.Category.Name);
    }

}
