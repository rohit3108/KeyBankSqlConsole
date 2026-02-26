
DELETE FROM dbo.Transactions_Staging;
DELETE FROM dbo.Transactions;
DELETE FROM dbo.AccountHolders;

-- Adding 10 accounts
INSERT INTO dbo.AccountHolders(AccountId, HolderName) VALUES
(1,'Rohit'),(2,'John'),(3,'Key Bank'),(4,'Apple'),(5,'Sompo'),
(6,'Interview'),(7,'Test'),(8,'Finance'),(9,'Travel'),(10,'Home');

-- Recent transactions (last 30 days): 5 per account
;WITH n AS (
    SELECT TOP (5) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i
    FROM sys.all_objects
)
INSERT INTO dbo.Transactions(TransactionId, AccountId, TransactionDate, Amount)
SELECT
    (a.AccountId * 100000) + n.i,                          
    a.AccountId,
    DATEADD(DAY, -n.i, GETDATE()),
    CAST((a.AccountId * 1000) + (n.i * 111.11) AS DECIMAL(18,2))
FROM dbo.AccountHolders a
CROSS JOIN n;

-- 2025 transactions: 3 per account (fixed year)
;WITH n AS (
    SELECT TOP (3) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i
    FROM sys.all_objects
)
INSERT INTO dbo.Transactions(TransactionId, AccountId, TransactionDate, Amount)
SELECT
    (a.AccountId * 100000) + 500 + n.i,
    a.AccountId,
    DATEFROMPARTS(2025, 1, 1) + (n.i - 1),                     
    CAST((a.AccountId * 10) + (n.i * 5.25) AS DECIMAL(18,2))
FROM dbo.AccountHolders a
CROSS JOIN n;

