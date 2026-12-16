
/*
    Day 9 - Reproduce a Deadlock

    Database: Day9IsolationDB
    Table: dbo.Accounts

    Run Session A in SSMS Window 1.
    Run Session B in SSMS Window 2.

    Expected result:
    SQL Server detects a deadlock.
    One session receives error 1205.
*/

USE Day9IsolationDB;
GO

/*
=========================================================
SESSION A - Execute in SSMS Window 1 (SPID 71)
=========================================================
*/

SET DEADLOCK_PRIORITY NORMAL;
GO

BEGIN TRANSACTION;

-- First acquire a lock on Account 1.
UPDATE dbo.Accounts
SET Balance = Balance + 100
WHERE AccountId = 1;

PRINT 'Session A locked Account 1';

-- Allow Session B to acquire its first lock.
WAITFOR DELAY '00:00:05';

-- Request Account 2, which Session B has locked.
UPDATE dbo.Accounts
SET Balance = Balance - 100
WHERE AccountId = 2;

PRINT 'Session A updated Account 2';

COMMIT TRANSACTION;
GO


/*
=========================================================
SESSION B - Execute in SSMS Window 2 (SPID 72)
=========================================================
*/

SET DEADLOCK_PRIORITY NORMAL;
GO

BEGIN TRANSACTION;

-- First acquire a lock on Account 2.
UPDATE dbo.Accounts
SET Balance = Balance + 200
WHERE AccountId = 2;

PRINT 'Session B locked Account 2';

-- Allow Session A to acquire its first lock.
WAITFOR DELAY '00:00:05';

-- Request Account 1, which Session A has locked.
UPDATE dbo.Accounts
SET Balance = Balance - 200
WHERE AccountId = 1;

PRINT 'Session B updated Account 1';

COMMIT TRANSACTION;
GO
