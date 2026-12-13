/* Non-destructive setup for the existing LocalDB database PaisaPalDb.
   This script does not drop the database or delete existing records. */
USE [PaisaPalDb];
GO
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.Categories (
  Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
  Name nvarchar(max) NOT NULL, Type nvarchar(max) NOT NULL, IsDefault bit NOT NULL);
END;
GO
IF OBJECT_ID(N'dbo.Transactions', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.Transactions (
  Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Transactions PRIMARY KEY,
  Title nvarchar(100) NOT NULL, Amount decimal(18,2) NOT NULL,
  Type nvarchar(max) NOT NULL, Category nvarchar(max) NOT NULL,
  Date datetime2 NOT NULL, Description nvarchar(max) NULL);
END;
GO
IF OBJECT_ID(N'dbo.Budgets', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.Budgets (
  Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Budgets PRIMARY KEY,
  Category nvarchar(max) NOT NULL, Amount decimal(18,2) NOT NULL,
  [Month] int NOT NULL, [Year] int NOT NULL);
END;
GO
IF OBJECT_ID(N'dbo.SavingsGoals', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.SavingsGoals (
  Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SavingsGoals PRIMARY KEY,
  Name nvarchar(max) NOT NULL, TargetAmount decimal(18,2) NOT NULL,
  CurrentAmount decimal(18,2) NOT NULL, Deadline datetime2 NULL, CreatedAt datetime2 NOT NULL);
END;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'IX_Budgets_Category_Month_Year' AND object_id=OBJECT_ID(N'dbo.Budgets'))
 CREATE UNIQUE INDEX IX_Budgets_Category_Month_Year ON dbo.Budgets(Category, [Month], [Year]);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name=N'Food' AND Type=N'Expense') INSERT dbo.Categories(Name,Type,IsDefault) VALUES(N'Food',N'Expense',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name=N'Transport' AND Type=N'Expense') INSERT dbo.Categories(Name,Type,IsDefault) VALUES(N'Transport',N'Expense',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name=N'Shopping' AND Type=N'Expense') INSERT dbo.Categories(Name,Type,IsDefault) VALUES(N'Shopping',N'Expense',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name=N'Bills' AND Type=N'Expense') INSERT dbo.Categories(Name,Type,IsDefault) VALUES(N'Bills',N'Expense',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name=N'Education' AND Type=N'Expense') INSERT dbo.Categories(Name,Type,IsDefault) VALUES(N'Education',N'Expense',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name=N'Salary' AND Type=N'Income') INSERT dbo.Categories(Name,Type,IsDefault) VALUES(N'Salary',N'Income',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name=N'Pocket Money' AND Type=N'Income') INSERT dbo.Categories(Name,Type,IsDefault) VALUES(N'Pocket Money',N'Income',1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name=N'Other' AND Type=N'Expense') INSERT dbo.Categories(Name,Type,IsDefault) VALUES(N'Other',N'Expense',1);
GO
SELECT name AS TableName FROM sys.tables WHERE name IN(N'Transactions',N'Categories',N'Budgets',N'SavingsGoals') ORDER BY name;
GO
