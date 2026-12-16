# Day 9 --- Isolation Levels and Read Anomalies

## Execution Results

**Database:** `Day9IsolationDB`\
**Platform:** Microsoft SQL Server\
**Client:** SQL Server Management Studio (SSMS)\
**Test approach:** Two separate SSMS query windows were used for
concurrent transactions.

------------------------------------------------------------------------

## 1. Objective

The objective was to reproduce the three common read anomalies and
verify the lowest SQL Server transaction isolation level that prevents
each anomaly.

  -----------------------------------------------------------------------
  Read anomaly            Isolation level used to Lowest isolation level
                          reproduce it            that prevents it
  ----------------------- ----------------------- -----------------------
  Dirty Read              `READ UNCOMMITTED`      `READ COMMITTED`

  Non-Repeatable Read     `READ COMMITTED`        `REPEATABLE READ`

  Phantom Read            `REPEATABLE READ`       `SERIALIZABLE`
  -----------------------------------------------------------------------

## 2. Test environment and sample data

The experiments were performed in the separate database
`Day9IsolationDB`. The existing QuotesApi application database was not
used for these tests.

### Accounts table

The Dirty Read and Non-Repeatable Read experiments used the account row
for AccountId `1`.

    AccountId AccountHolder     Initial Balance
  ----------- --------------- -----------------
            1 Ganesh                  10,000.00

### Students table

The Phantom Read experiment queried:

``` sql
SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE Marks > 80;
```

The experiment used student rows including:

    StudentId StudentName     Marks
  ----------- ------------- -------
            1 Ganesh             85
            3 Abhishek           90
            4 Tejas              95

The screenshots show these rows in the Phantom Read tests. Additional
rows were inserted in separate test steps as described below.

------------------------------------------------------------------------

## 3. Dirty Read

### 3.1 Reproduction --- `READ UNCOMMITTED`

**Session A --- Writer**

1.  A transaction was started.
2.  Ganesh's balance was changed from `10000` to `5000`.
3.  The transaction was left uncommitted.

``` sql
BEGIN TRANSACTION;

UPDATE dbo.Accounts
SET Balance = 5000
WHERE AccountId = 1;
```

Session A could see the uncommitted balance of `5000`.

**Session B --- Reader**

Session B used `READ UNCOMMITTED` and selected the same account row.

``` sql
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;
```

**Observed result:** Session B read the uncommitted balance `5000`.

**Session A --- Rollback**

Session A then rolled back its transaction:

``` sql
ROLLBACK TRANSACTION;
```

The account balance returned to `10000`.

**Result:** A Dirty Read was reproduced. Session B had read a value that
was subsequently rolled back by Session A.

### 3.2 Prevention --- `READ COMMITTED`

**Session A --- Writer**

A new transaction changed the balance to `6000` without committing:

``` sql
BEGIN TRANSACTION;

UPDATE dbo.Accounts
SET Balance = 6000
WHERE AccountId = 1;
```

**Session B --- Reader**

Session B used `READ COMMITTED` and selected the same row:

``` sql
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;
```

**Observed behaviour:** The read waited while Session A held the
exclusive lock on the updated row.

Session A rolled back:

``` sql
ROLLBACK TRANSACTION;
```

Session B then completed and read the committed balance `10000`.

**Result:** The uncommitted value was not read. `READ COMMITTED`
prevented the Dirty Read in this lock-based SQL Server test.

------------------------------------------------------------------------

## 4. Non-Repeatable Read

### 4.1 Reproduction --- `READ COMMITTED`

**Session A --- Reader**

Session A used `READ COMMITTED`, began a transaction, and read AccountId
`1`.

``` sql
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;

BEGIN TRANSACTION;

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;
```

The first read returned a balance of `10000`.

**Session B --- Writer**

Session B updated the same account row and committed the change:

``` sql
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;

BEGIN TRANSACTION;

UPDATE dbo.Accounts
SET Balance = 7000
WHERE AccountId = 1;

COMMIT TRANSACTION;
```

**Session A --- Second read**

Session A executed the same SELECT again before ending its transaction.

``` sql
SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;
```

**Observed result:**

  Read            Balance
  ------------- ---------
  First read       10,000
  Second read       7,000

Session A read the same row twice and received different committed
values.

**Result:** A Non-Repeatable Read was reproduced.

### 4.2 Prevention --- `REPEATABLE READ`

**Session A --- Reader**

Session A set `REPEATABLE READ` before beginning its transaction, then
read AccountId `1`.

``` sql
SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;

BEGIN TRANSACTION;

SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;
```

The test used the balance `7000` as the value to be protected during
this transaction.

**Session B --- Writer**

Session B attempted to update the same row:

``` sql
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;

BEGIN TRANSACTION;

UPDATE dbo.Accounts
SET Balance = 500
WHERE AccountId = 1;

COMMIT TRANSACTION;
```

**Observed behaviour:** Session B's UPDATE waited while Session A held
the shared lock.

**Session A --- Second read and commit**

Session A read the row again and still saw `7000`, then committed its
transaction.

``` sql
SELECT AccountId, AccountHolder, Balance
FROM dbo.Accounts
WHERE AccountId = 1;

COMMIT TRANSACTION;
```

After Session A committed, Session B was able to continue and complete
its update.

**Result:** The value read by Session A remained unchanged throughout
its transaction. `REPEATABLE READ` prevented the Non-Repeatable Read.

------------------------------------------------------------------------

## 5. Phantom Read

### 5.1 Reproduction --- `REPEATABLE READ`

**Session A --- Reader**

Session A set `REPEATABLE READ`, began a transaction, and selected
students with marks greater than `80`.

``` sql
SET TRANSACTION ISOLATION LEVEL REPEATABLE READ;

BEGIN TRANSACTION;

SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE Marks > 80;
```

**First observed result:** Two rows were returned:

  StudentName     Marks
  ------------- -------
  Ganesh             85
  Abhishek           90

**Session B --- Writer**

Session B inserted a new matching student and committed:

``` sql
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;

BEGIN TRANSACTION;

INSERT INTO dbo.Students (StudentId, StudentName, Marks)
VALUES (4, 'Tejas', 95);

COMMIT TRANSACTION;
```

**Session A --- Second read**

Session A repeated the same SELECT while its transaction remained open:

``` sql
SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE Marks > 80;
```

**Observed result in the supplied screenshots:** Three rows were
returned:

  StudentName     Marks
  ------------- -------
  Ganesh             85
  Abhishek           90
  Tejas              95

The same predicate returned an additional matching row after the
concurrent insert.

**Result:** A Phantom Read was reproduced. `REPEATABLE READ` protected
the rows already read but did not prevent a new matching row from
appearing.

Session A then ended the reproduction transaction with:

``` sql
COMMIT TRANSACTION;
```

### 5.2 Prevention --- `SERIALIZABLE`

**Session A --- Reader**

Session A used `SERIALIZABLE`, began a transaction, and selected
students with marks greater than `80`.

``` sql
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;

BEGIN TRANSACTION;

SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE Marks > 80;
```

**Observed initial result in the supplied screenshot:**

    StudentId StudentName     Marks
  ----------- ------------- -------
            1 Ganesh             85
            3 Abhishek           90
            4 Tejas              95

Three matching rows were returned.

**Session B --- Writer**

The supplied screenshot shows Session B (SPID `65`) attempting to insert
a new matching row while Session A (SPID `60`) had the `SERIALIZABLE`
transaction open:

``` sql
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;

BEGIN TRANSACTION;

INSERT INTO dbo.Students (StudentId, StudentName, Marks)
VALUES (6, 'Suraj', 96);

COMMIT TRANSACTION;
```

**Observed behaviour in the supplied screenshot:** SSMS showed Session B
executing and waiting while Session A's `SERIALIZABLE` transaction
remained open.

This is consistent with SQL Server protecting the predicate's key range
and blocking the insert that would create a phantom row.

**Important evidence status:** The supplied screenshots show the initial
three-row result and Session B's executing INSERT. They do not show the
subsequent repeated SELECT under `SERIALIZABLE`, Session A's COMMIT,
Session B's successful completion, or the final verification of
StudentId `6`. Those final outputs should be captured and added before
describing the entire prevention sequence as fully verified.

**Expected final verification query:**

``` sql
SELECT StudentId, StudentName, Marks
FROM dbo.Students
WHERE StudentId = 6;
```

Expected row after Session A commits and Session B completes:

    StudentId StudentName     Marks
  ----------- ------------- -------
            6 Suraj              96

------------------------------------------------------------------------

## 6. Screenshot evidence register

Store the screenshots in the `Screenshots` folder and use the following
names, or update the names here to match the actual files.

  ------------------------------------------------------------------------------
  Suggested screenshot name                  Evidence represented
  ------------------------------------------ -----------------------------------
  `01_DirtyRead_Uncommitted.png`             Session B reading the uncommitted
                                             account balance

  `02_DirtyRead_Rollback.png`                Session A rollback and restored
                                             balance

  `03_DirtyRead_ReadCommitted_Blocked.png`   Session B waiting under READ
                                             COMMITTED

  `04_NonRepeatableRead_FirstRead.png`       First account balance read

  `05_NonRepeatableRead_SecondRead.png`      Second read showing the changed
                                             balance

  `06_RepeatableRead_BlockedUpdate.png`      Writer waiting while reader holds
                                             REPEATABLE READ

  `07_PhantomRead_FirstRead.png`             Initial two matching students

  `08_PhantomRead_AfterInsert.png`           Three matching students including
                                             Tejas

  `09_Serializable_InitialRead.png`          SERIALIZABLE transaction showing
                                             three matching students

  `10_Serializable_InsertBlocked.png`        Session B INSERT executing while
                                             Session A is open

  `11_Serializable_SecondRead.png`           Repeated SELECT before Session A
                                             commits

  `12_Serializable_InsertCompleted.png`      Session B INSERT completes after
                                             Session A commits

  `13_Serializable_FinalVerification.png`    StudentId 6 (Suraj) visible after
                                             the insert
  ------------------------------------------------------------------------------

The screenshots currently supplied for the Phantom Read experiment
directly support the initial two-row result, the later three-row result,
the SERIALIZABLE initial three-row result, and the blocked Session B
INSERT. Add the remaining screenshots when captured.

------------------------------------------------------------------------

## 7. Final comparison and conclusion

  Isolation level      Dirty Read   Non-Repeatable Read   Phantom Read
  -------------------- ------------ --------------------- --------------
  `READ UNCOMMITTED`   Possible     Possible              Possible
  `READ COMMITTED`     Prevented    Possible              Possible
  `REPEATABLE READ`    Prevented    Prevented             Possible
  `SERIALIZABLE`       Prevented    Prevented             Prevented

### Conclusion

The experiments demonstrate how SQL Server transaction isolation levels
control concurrent reads and writes.

-   `READ COMMITTED` prevents a transaction from reading uncommitted
    changes.
-   `REPEATABLE READ` keeps rows read by a transaction protected against
    changes until the transaction ends.
-   `SERIALIZABLE` additionally protects key ranges so concurrent
    inserts cannot introduce phantom rows matching the transaction's
    predicate.

The lowest isolation levels that prevent the three anomalies are:

1.  Dirty Read --- `READ COMMITTED`
2.  Non-Repeatable Read --- `REPEATABLE READ`
3.  Phantom Read --- `SERIALIZABLE`

**Submission note:** Complete and attach the outstanding SERIALIZABLE
prevention screenshots before marking every result as fully verified.
