# ExpenseTracker.Api - ASP.NET Core 實戰學習紀錄

本專案是為了突破過去在 ASP.NET Framework 高度依賴公司封裝 `.dll` 的開發限制，從零開始親手建構的現代 **ASP.NET Core Web API** 練習專案。透過「個人記帳與預算管理 API」實踐分層架構、依賴注入（DI）、Entity Framework Core 與 Docker 容器化資料庫。

## 專案需求
建立「分類 (Category)」與「消費紀錄 (Transaction)」的 CRUD API（例如：餐飲、交通；金額、日期、備註）。
實作查詢過濾：支援依「月份」、「分類」篩選消費紀錄，並做分頁（Pagination）。

---

## 🎯 學習目標與核心技術

* **脫離黑盒子框架**：不依賴前人封裝，親手從空白專案建立 HTTP 管線與 DI 註冊。
* **分層架構與 SOLID 實踐**：將職責拆分為 `Controller` $\rightarrow$ `Service (Interface + 實作)` $\rightarrow$ `AppDbContext` $\rightarrow$ `Database`，並使用 `DTO` 隔離對外資料與資料庫 `Entity`。
* **EF Core Code-First**：透過 C# 類別定義資料表結構、外鍵關聯與種子資料（Seed Data），並使用 Migration 管理資料庫版本。
* **Docker 資料庫環境**：使用 Docker 容器在本機運行獨立的 SQL Server 2022 開發環境。

---

## 📂 專案資料夾結構

```text
ExpenseTracker.Api/
├── Controllers/          # 接收 HTTP 請求、驗證輸入、呼叫 Service、回傳標準狀態碼
├── DTOs/                 # 對外傳輸資料物件 (Request / Response)，避免直接暴露 Entity
├── Data/                 # 資料庫上下文 (AppDbContext) 與欄位精度設定
├── Entities/             # 對應資料表的實體類別 (Category, Transaction)
├── Migrations/           # EF Core 自動產生的資料庫遷移腳本
├── Services/             # 核心商業邏輯層 (ITransactionService, TransactionService)
├── appsettings.json      # 資料庫連線字串與系統組態
└── Program.cs            # 程式進入點、DI 容器註冊與 Middleware 管線設定
```

---

## 🛠️ 從 0 到 1 實作指令全紀錄

### 1. 建立 Web API 專案與 Visual Studio 方案檔

```powershell
# 建立使用傳統 Controller 架構的 Web API 專案
dotnet new webapi -n ExpenseTracker.Api --use-controllers -f net8.0
cd ExpenseTracker.Api

cd ExpenseTracker.Api

# 建立 Visual Studio 方案檔 (.sln) 並加入專案
dotnet new sln -n ExpenseTracker
dotnet sln add ExpenseTracker.Api.csproj
```

### 2. 安裝 EF Core 與 Swagger 套件（對齊 .NET 8 LTS 版本）

```powershell
# 安裝 EF Core SQL Server 與設計工具套件（指定 8.0.* 匹配目標框架）
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.*
dotnet add package Microsoft.EntityFrameworkCore.Design --version 8.0.*

# 安裝 Swagger API 文件與測試介面套件
dotnet add package Swashbuckle.AspNetCore --version 6.6.2

# 還原套件並確認建置成功
dotnet restore
dotnet build
```

### 3. 使用 Docker 在本機啟動 SQL Server 2022 容器

```powershell
# 背景啟動 SQL Server 2022 容器，並將容器 1433 Port 映射至本機 1433
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Password123" -p 1433:1433 --name sql-dev -d mcr.microsoft.com/mssql/server:2022-latest

# 確認容器運行狀態
docker ps
```

### 4. 設定 `appsettings.json` 連線字串

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=ExpenseTrackerDb;User Id=sa;Password=YourStrong@Password123;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### 5. 執行 EF Core Code-First 資料庫遷移

```powershell
# 安裝全域 EF CLI 工具（若尚未安裝）
dotnet tool install --global dotnet-ef

# 產生初始資料表與種子資料的遷移腳本
dotnet ef migrations add InitialCreate

# 正式在 Docker SQL Server 中建立 ExpenseTrackerDb 資料庫與資料表
dotnet ef database update
```

### 6. 啟動專案與 Swagger 測試

```powershell
dotnet run
```

啟動後前往 `https://localhost:7073/swagger` 即可透過網頁介面測試各支 API 端點。
