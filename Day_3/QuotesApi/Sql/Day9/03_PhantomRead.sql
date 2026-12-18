
/*
====================================================
DAY 9 - PHANTOM READ
Database: Day9IsolationDB
====================================================

OBJECTIVE:
Understand and reproduce a Phantom Read.

REPRODUCTION:
REPEATABLE READ

PREVENTION:
SERIALIZABLE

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

SELECT StudentId, StudentName, Marks
FROM dbo.Students
ORDER BY StudentId;

-- Expected initial records for the experiment:
-- Ganesh     = 85
-- Abhishek   = 90
--
-- Both records satisfy Marks > 80.
--
-- Tejas (95) is inserted during the reproduction
-- experiment if StudentId 4 does not already exist.


-- ================================================
-- STEP 2: Reproduce Phantom Read
-- SESSION A: Reader using REPEATABLE READ
-- ================================================

-- Execute in SESSION A.

USE Day9IsolationDB;
GO

SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;
GO

SELECT @@SPID AS SessionA;
GO

BEGIN TRANSACTION;

-- First read: find students with marks above 80.

SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE Marks > 80;

-- Expected before insertion:
-- Ganesh       85
-- Abhishek     90
--
-- Keep this transaction open.
-- Do not COMMIT yet.


-- ================================================
-- STEP 3: SESSION B - Insert a Matching Student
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

INSERT INTO dbo.Students (StudentId, StudentName, Marks)
VALUES (4, 'Tejas', 95);

COMMIT TRANSACTION;

-- Expected:
-- INSERT completes successfully.
-- New student Tejas has Marks = 95.
--
-- This row matches Session A's WHERE condition.


-- ================================================
-- STEP 4: SESSION A - Repeat the Same SELECT
-- ================================================

-- Return to SESSION A.

SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE Marks > 80;

-- Expected:
-- Ganesh       85
-- Abhishek     90
-- Tejas        95
--
-- First query returned 2 rows.
-- Second query returned 3 rows.
--
-- The newly appearing row is called a PHANTOM ROW.
--
-- This is a PHANTOM READ.


-- Finish the transaction.

COMMIT TRANSACTION;


-- ================================================
-- STEP 5: Prepare SERIALIZABLE Prevention Test
-- ================================================

-- Verify the current matching students.

SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE Marks > 80;

-- Expected:
-- Ganesh       85
-- Abhishek     90
-- Tejas        95
--
-- These 3 records are the starting data
-- for the prevention experiment.


-- ================================================
-- STEP 6: Prevent Phantom Read
-- SESSION A: Reader using SERIALIZABLE
-- ================================================

-- Execute in SESSION A.

SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
GO

SELECT @@SPID AS SessionA;
GO

BEGIN TRANSACTION;

-- First read.

SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE Marks > 80;

-- Expected:
-- 3 matching students.
--
-- Keep the transaction open.
-- Do not COMMIT yet.


-- ================================================
-- STEP 7: SESSION B - Try to Insert a Phantom Row
-- ================================================

-- Execute in SESSION B while Session A
-- SERIALIZABLE transaction is open.

SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
GO

SELECT @@SPID AS SessionB;
GO

BEGIN TRANSACTION;

INSERT INTO dbo.Students (StudentId, StudentName, Marks)
VALUES (6, 'Suraj', 96);

COMMIT TRANSACTION;

-- Expected:
-- Session B is blocked.
--
-- SERIALIZABLE holds key-range locks to prevent
-- new matching rows from being inserted.
--
-- Keep Session B executing.
-- Do not cancel the query.


-- ================================================
-- STEP 8: SESSION A - Repeat the Same SELECT
-- ================================================

-- Return to SESSION A.

SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE Marks > 80;

-- Expected:
-- Ganesh       85
-- Abhishek     90
-- Tejas        95
--
-- Suraj does not appear.
--
-- The result remains unchanged because
-- SERIALIZABLE prevents phantom insertion.


-- ================================================
-- STEP 9: SESSION A - Commit Transaction
-- ================================================

COMMIT TRANSACTION;

-- Expected:
-- Session A releases its key-range locks.
-- Session B's INSERT is now allowed to continue.
--
-- Session B should complete and commit.
--
-- Suraj is now inserted successfully.


-- ================================================
-- STEP 10: Verify the Newly Inserted Record
-- ================================================

USE Day9IsolationDB;
GO

SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE StudentId = 6;

-- Expected:
-- StudentId   = 6
-- StudentName = Suraj
-- Marks       = 96


-- ================================================
-- STEP 11: Verify Final Matching Records
-- ================================================

SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE Marks > 80
ORDER BY StudentId;

-- Expected:
-- Ganesh       85
-- Abhishek     90
-- Tejas        95
-- Suraj        96


-- ================================================
-- STEP 12: Verify Transaction Cleanup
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

1. REPEATABLE READ prevents changes to rows
   already read but does not prevent phantom rows.

2. Session A initially reads 2 matching students.

3. Session B inserts Tejas with Marks = 95.

4. Session A repeats the SELECT and gets 3 rows.

5. This demonstrates a PHANTOM READ.

6. SERIALIZABLE prevents phantom rows through
   key-range locking.

7. Session B's INSERT waits until Session A commits.

8. After Session A commits, Session B inserts Suraj.

CONCLUSION:
SERIALIZABLE is the lowest isolation level
that prevents Phantom Reads.
====================================================
*/
