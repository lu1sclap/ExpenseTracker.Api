using ExpenseTracker.Api.DTOs;

namespace ExpenseTracker.Api.Services;

public interface ICategoryService
{
    Task<IEnumerable<CategoryResponse>> GetCategoriesAsync(string? type = null, int page = 1, int pageSize = 10);
    Task<CategoryResponse> CreateCategoryAsync(CreateCategoryRequest request);

    Task<CategoryResponse?> UpdateCategoryAsync(int id,UpdateCategoryRequest request);
    Task<CategoryResponse?> DeleteCategoryAsync(int id);
}
