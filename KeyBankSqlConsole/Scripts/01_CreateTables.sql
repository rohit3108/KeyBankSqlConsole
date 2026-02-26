-- Rerunnable setup
IF OBJECT_ID('dbo.Transactions_Staging', 'U') IS NOT NULL DROP TABLE dbo.Transactions_Staging;
IF OBJECT_ID('dbo.Transactions', 'U') IS NOT NULL DROP TABLE dbo.Transactions;
IF OBJECT_ID('dbo.AccountHolders', 'U') IS NOT NULL DROP TABLE dbo.AccountHolders;

CREATE TABLE AccountHolders (
    AccountId INT PRIMARY KEY,
    HolderName VARCHAR(100)
);


CREATE TABLE Transactions (
    TransactionId INT PRIMARY KEY,
    AccountId INT,
    TransactionDate DATETIME,
    Amount DECIMAL(18,2),
    FOREIGN KEY (AccountId) REFERENCES AccountHolders(AccountId)
);

-- Staging table for updates
CREATE TABLE dbo.Transactions_Staging
(
    TransactionId     INT        NOT NULL,
    TransactionDate   DATETIME2(0)  NOT NULL,
    Amount            DECIMAL(18,2) NOT NULL
);

