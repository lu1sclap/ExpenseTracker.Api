# ExpenseTracker.Api - ASP.NET Core 實戰學習紀錄

本專案是為了突破過去在 ASP.NET Framework 高度依賴公司封裝 `.dll` 的開發限制，從零開始親手建構的現代 **ASP.NET Core Web API** 練習專案。透過「個人記帳與預算管理 API」實踐分層架構、依賴注入（DI）、Entity Framework Core 與 Docker 容器化資料庫。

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
