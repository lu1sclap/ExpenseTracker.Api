using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    // Controller 只依賴介面，完全不知道背後是 SQLite 還是 SQL Server
    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? month, [FromQuery] int? categoryId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _transactionService.GetTransactionsAsync(month, categoryId, page, pageSize);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTransactionRequest request)
    {
        var created = await _transactionService.CreateTransactionAsync(request);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTransactionRequest request)
    {
        var updated = await _transactionService.UpdateTransactionAsync(id, request);

        if (updated == null)
        {
            return NotFound($"找不到 ID 為 {id} 的消費紀錄");
        }
        
        return Ok(updated);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _transactionService.DeleteTransactionAsync(id);

        if (deleted == null)
        {
            return NotFound($"找不到 ID 為 {id} 的消費紀錄");
        }

        return Ok(deleted);
    }
}
