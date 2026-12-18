
/*
====================================================
DAY 9 - DIRTY READ
Database: Day9IsolationDB
====================================================

OBJECTIVE:
Understand and reproduce a Dirty Read.

REPRODUCTION:
READ UNCOMMITTED

PREVENTION:
READ COMMITTED

SESSION A = Writer
SESSION B = Reader

IMPORTANT:
Execute Session A and Session B sections in
separate SSMS query windows.

Do not execute the entire file as one batch.
Follow the execution order in the comments.
*/


-- ================================================
-- STEP 1: Verify Initial Database State
-- Execute in either session
-- ================================================

USE Day9IsolationDB;
GO

SELECT
    AccountId,
    AccountHolder,
    Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- AccountId = 1
-- AccountHolder = Ganesh
-- Balance = 10000.00


-- ================================================
-- STEP 2: Reproduce Dirty Read
-- SESSION A: Writer
-- ================================================

-- Execute in SESSION A

USE Day9IsolationDB;
GO

SELECT @@SPID AS SessionA;
GO

-- Ensure the starting balance is 10000.
-- Run this only when no experiment transaction is open.

UPDATE dbo.Accounts
SET Balance = 10000
WHERE AccountId = 1;
GO

-- Start a transaction.

BEGIN TRANSACTION;

-- Update the balance without committing.

UPDATE dbo.Accounts
SET Balance = 5000
WHERE AccountId = 1;

-- Verify the uncommitted value in Session A.

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- Balance = 5000
--
-- IMPORTANT:
-- Do not COMMIT or ROLLBACK yet.
-- Keep Session A transaction open.


-- ================================================
-- STEP 3: SESSION B - Read Uncommitted
-- ================================================

-- Execute in SESSION B while Session A is open.

USE Day9IsolationDB;
GO

SELECT @@SPID AS SessionB;
GO

-- Set the isolation level.

SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;
GO

-- Read the account balance.

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- Balance = 5000
--
-- Explanation:
-- Session B reads the uncommitted value written
-- by Session A.
--
-- This is called a DIRTY READ.


-- ================================================
-- STEP 4: SESSION A - Rollback Transaction
-- ================================================

-- Return to SESSION A.

ROLLBACK TRANSACTION;

-- Verify the balance after rollback.

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- Balance = 10000
--
-- Explanation:
-- Session A rolls back its uncommitted update.
-- The balance returns to its original value.
--
-- Session B had already read the temporary
-- value of 5000. Therefore, a Dirty Read occurred.


-- ================================================
-- STEP 5: Prevent Dirty Read
-- SESSION A: Writer
-- ================================================

-- Execute in SESSION A.

BEGIN TRANSACTION;

UPDATE dbo.Accounts
SET Balance = 6000
WHERE AccountId = 1;

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected in Session A:
-- Balance = 6000
--
-- Keep this transaction open.
-- Do not COMMIT or ROLLBACK yet.


-- ================================================
-- STEP 6: SESSION B - Read Committed
-- ================================================

-- Execute in SESSION B while Session A
-- still has its transaction open.

SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
GO

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- This SELECT waits because Session A holds
-- an exclusive lock on the updated row.
--
-- Session B cannot read the uncommitted value.
--
-- While Session B is waiting, return to Session A.


-- ================================================
-- STEP 7: SESSION A - Rollback
-- ================================================

-- Execute in SESSION A while Session B is waiting.

ROLLBACK TRANSACTION;

-- Explanation:
-- Session A releases its exclusive lock.
-- The uncommitted update is discarded.
--
-- Session B's SELECT should now complete.
--
-- Expected in Session B:
-- Balance = 10000
--
-- Dirty Read is prevented by READ COMMITTED.


-- ================================================
-- STEP 8: Verify Final Database State
-- ================================================

-- Execute in a fresh query window.

USE Day9IsolationDB;
GO

SELECT
    AccountId,
    AccountHolder,
    Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected final balance:
-- 10000.00


-- ================================================
-- STEP 9: Verify Transaction Cleanup
-- Execute in Session A and Session B separately.
-- ================================================

SELECT
    @@SPID AS SessionId,
    @@TRANCOUNT AS OpenTransactionCount,
    XACT_STATE() AS TransactionState;

-- Expected:
-- OpenTransactionCount = 0
-- TransactionState = 0


/*
====================================================
FINAL OBSERVATION
====================================================

1. READ UNCOMMITTED allows Dirty Reads.

2. Session B reads the uncommitted balance
   of 5000 from Session A.

3. Session A rolls back, restoring 10000.

4. READ COMMITTED prevents Dirty Reads.

5. Session B waits for Session A's transaction
   to finish before reading the balance.

6. After rollback, Session B reads 10000.

CONCLUSION:
READ COMMITTED is the lowest isolation level
that prevents Dirty Reads.
====================================================
*/
