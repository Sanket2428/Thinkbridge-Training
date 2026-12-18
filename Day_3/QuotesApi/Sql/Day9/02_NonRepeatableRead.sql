
/*
====================================================
DAY 9 - NON-REPEATABLE READ
Database: Day9IsolationDB
====================================================

OBJECTIVE:
Understand and reproduce a Non-Repeatable Read.

REPRODUCTION:
READ COMMITTED

PREVENTION:
REPEATABLE READ

SESSION A = Reader
SESSION B = Writer

IMPORTANT:
Execute Session A and Session B sections in
separate SSMS query windows.

Do not execute the entire file as one batch.
Follow the execution order in the comments.
*/


-- ================================================
-- STEP 1: Verify Initial Database State
-- Execute before starting the experiment.
-- ================================================

USE Day9IsolationDB;
GO

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- Ganesh = 10000.00


-- ================================================
-- STEP 2: Reproduce Non-Repeatable Read
-- SESSION A: Reader
-- ================================================

-- Execute in SESSION A.

USE Day9IsolationDB;
GO

SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
GO

SELECT @@SPID AS SessionA;
GO

BEGIN TRANSACTION;

-- First read.

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- Balance = 10000.00
--
-- Keep this transaction open.
-- Do not COMMIT yet.


-- ================================================
-- STEP 3: SESSION B - Update the Balance
-- ================================================

-- Execute in SESSION B while Session A
-- transaction is still open.

USE Day9IsolationDB;
GO

SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
GO

SELECT @@SPID AS SessionB;
GO

BEGIN TRANSACTION;

UPDATE dbo.Accounts
SET Balance = 7000
WHERE AccountId = 1;

COMMIT TRANSACTION;

-- Expected:
-- Update completes successfully.
-- Balance is now 7000.


-- ================================================
-- STEP 4: SESSION A - Read the Same Row Again
-- ================================================

-- Return to SESSION A.

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- First read  = 10000
-- Second read = 7000
--
-- The same SELECT returned a different value.
-- This is called a NON-REPEATABLE READ.


-- Finish the transaction.

COMMIT TRANSACTION;


-- ================================================
-- STEP 5: Prevent Non-Repeatable Read
-- SESSION A: Reader using REPEATABLE READ
-- ================================================

-- Execute in SESSION A.

BEGIN TRANSACTION;

SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;
GO

-- Note:
-- If executing this section independently,
-- set the isolation level before BEGIN TRANSACTION.

-- First read.

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- Balance = 7000
--
-- Keep the transaction open.
-- Do not COMMIT yet.


-- ================================================
-- STEP 6: SESSION B - Try to Update the Same Row
-- ================================================

-- Execute in SESSION B while Session A
-- is holding its REPEATABLE READ transaction.

SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
GO

BEGIN TRANSACTION;

UPDATE dbo.Accounts
SET Balance = 500
WHERE AccountId = 1;

COMMIT TRANSACTION;

-- Expected:
-- Session B is blocked because Session A
-- holds a shared lock on the row.
--
-- Do not cancel Session B.


-- ================================================
-- STEP 7: SESSION A - Read the Row Again
-- ================================================

-- Return to SESSION A.

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- Balance = 7000
--
-- The value remains unchanged because
-- REPEATABLE READ holds the shared lock
-- until the transaction completes.


-- ================================================
-- STEP 8: SESSION A - Commit Transaction
-- ================================================

COMMIT TRANSACTION;

-- Expected:
-- Session A releases its shared lock.
-- Session B's UPDATE is now allowed to continue.
--
-- Session B should complete and commit.
--
-- Final balance becomes 500.


-- ================================================
-- STEP 9: Verify Final Database State
-- ================================================

USE Day9IsolationDB;
GO

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

-- Expected:
-- AccountId = 1
-- AccountHolder = Ganesh
-- Balance = 500.00


-- ================================================
-- STEP 10: Verify Transaction Cleanup
-- Run separately in Session A and Session B.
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

1. READ COMMITTED allows Non-Repeatable Reads.

2. Session A reads balance 10000.

3. Session B updates and commits balance 7000.

4. Session A reads the same row again and gets 7000.

5. REPEATABLE READ prevents this anomaly.

6. Session A holds a shared lock until COMMIT.

7. Session B must wait before updating the row.

CONCLUSION:
REPEATABLE READ is the lowest isolation level
that prevents Non-Repeatable Reads.
====================================================
*/
