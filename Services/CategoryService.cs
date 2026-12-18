using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    // 透過建構子注入 AppDbContext
    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoryResponse>> GetCategoriesAsync(string? type, int page = 1, int pageSize = 10)
    {

        var query = _context.Categories
        .AsNoTracking() // 純讀取不追蹤變更，提升查詢效能
        .AsQueryable();

        // 若有傳入 type (例如 "Expense" 或 "Income") 才進行篩選
        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(c => c.Type == type);
        }

        return await query
            .OrderBy(c => c.Id) // 分類通常依 Id 或 Name 正序排列
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Type))
            .ToListAsync();
    }

    public async Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request)
    {
        // 商業邏輯檢查：確認分類存在
        // FindAsync 只能拿主鍵 Id（型別 int）去查資料，因此用 AnyAsync 篩選資料
        var category = await _context.Categories.AnyAsync(c => c.Name == request.Name && c.Type == request.Type);

        if (category)
        {
            throw new ArgumentException($"分類「{request.Name}」（{request.Type}）已經存在");
        }

        var entity = new Category
        {
            Name = request.Name,
            Type = request.Type
        };

        _context.Categories.Add(entity);
        await _context.SaveChangesAsync();

        return new CategoryResponse(
            entity.Id, entity.Name, entity.Type);
    }

    public async Task<CategoryResponse?> UpdateCategoryAsync(int id, UpdateCategoryRequest request)
    {
        // 商業邏輯檢查：確認分類存在
        // FindAsync 只能拿主鍵 Id（型別 int）去查資料，因此用 AnyAsync 篩選資料
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            return null;
        }

        category.Name = request.Name;
        category.Type = request.Type;
        await _context.SaveChangesAsync();

        return new CategoryResponse(
            category.Id, category.Name, category.Type);
    }

    public async Task<CategoryResponse?> DeleteCategoryAsync(int id)
    {
        var entity = await _context.Categories.FirstOrDefaultAsync(t => t.Id == id);
        if (entity == null)
        {
            return null;
        }

        // 檢查是否有交易明細正在使用此分類
        var hasTransactions = await _context.Transactions
            .AnyAsync(t => t.CategoryId == id);

        if (hasTransactions)
        {
            throw new InvalidOperationException("此分類底下已有交易明細，無法刪除。");
        }

        _context.Categories.Remove(entity);
        await _context.SaveChangesAsync();

        return new CategoryResponse(
        entity.Id, entity.Name, entity.Type);
    }

}
