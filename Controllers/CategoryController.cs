using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryservice;

    // Controller 只依賴介面，完全不知道背後是 SQLite 還是 SQL Server
    public CategoryController(ICategoryService categoryservice)
    {
        _categoryservice = categoryservice;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? type, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _categoryservice.GetCategoriesAsync(type, page, pageSize);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
    {
        var created = await _categoryservice.CreateCategoryAsync(request);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryRequest request)
    {
        var updated = await _categoryservice.UpdateCategoryAsync(id, request);

        if (updated == null)
        {
            return NotFound($"找不到 ID 為 {id} 的消費紀錄");
        }

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _categoryservice.DeleteCategoryAsync(id);

        if (deleted == null)
        {
            return NotFound($"找不到 ID 為 {id} 的消費紀錄");
        }

        return Ok(deleted);
    }
}
