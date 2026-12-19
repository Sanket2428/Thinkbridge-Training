
/*
    Day 9 - Fix Deadlock Using Consistent Lock Ordering

    Database: Day9IsolationDB
    Table: dbo.Accounts

    Run Session A in SSMS Window 1.
    Run Session B in SSMS Window 2.

    Both transactions acquire locks in this order:
    1. Account 1
    2. Account 2

    Expected result:
    Both transactions complete successfully.
    One transaction may wait, but no circular wait occurs.
*/

USE Day9IsolationDB;
GO

/*
=========================================================
SESSION A - Execute in SSMS Window 1
=========================================================
*/

BEGIN TRANSACTION;

-- Acquire the first lock on Account 1.
UPDATE dbo.Accounts
SET Balance = Balance + 100
WHERE AccountId = 1;

PRINT 'Session A updated Account 1';

-- Give Session B an opportunity to request Account 1.
WAITFOR DELAY '00:00:05';

-- Acquire the second lock on Account 2.
UPDATE dbo.Accounts
SET Balance = Balance - 100
WHERE AccountId = 2;

PRINT 'Session A updated Account 2';

COMMIT TRANSACTION;
PRINT 'Session A committed successfully';
GO


/*
=========================================================
SESSION B - Execute in SSMS Window 2
=========================================================
*/

BEGIN TRANSACTION;

-- Acquire the first lock on Account 1.
UPDATE dbo.Accounts
SET Balance = Balance - 200
WHERE AccountId = 1;

PRINT 'Session B updated Account 1';

-- Acquire the second lock on Account 2.
UPDATE dbo.Accounts
SET Balance = Balance + 200
WHERE AccountId = 2;

PRINT 'Session B updated Account 2';

COMMIT TRANSACTION;
PRINT 'Session B committed successfully';
GO
