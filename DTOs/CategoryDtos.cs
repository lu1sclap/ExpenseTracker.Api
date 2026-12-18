namespace ExpenseTracker.Api.DTOs;

// 前端新增種類
public record CreateCategoryRequest( string Name, string Type);

//修改種類
public record UpdateCategoryRequest(string Name,string Type);

// 回傳給前端看
public record CategoryResponse(int Id, string Name, string Type);


