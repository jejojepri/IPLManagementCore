--Database Setup
CREATE DATABASE IPL_DB;
GO
USE IPL_DB;

-- 1.  TABEL USERS
CREATE TABLE Users (
    Id INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE,
    PasswordHash NVARCHAR(255),
    Role NVARCHAR(20), -- Admin, Supervisor, User
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);

--2. TABEL RESIDENTS
CREATE TABLE Residents (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100),
    Block NVARCHAR(20),
    MoveInDate DATE,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    UserId INT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

--3. Table JENIS PEMBAYARAN
CREATE TABLE PaymentTypes (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(50), -- IPL, Denda, Sumbangan
    IsMonthly BIT DEFAULT 1
);

--4 Table TAGIHAN (BILLS)
CREATE TABLE Bills (
    Id INT IDENTITY PRIMARY KEY,
    ResidentId INT,
    PaymentTypeId INT,
    PeriodMonth INT,
    PeriodYear INT,
    Amount DECIMAL(18,2),
    Penalty DECIMAL(18,2) DEFAULT 0,
    IsPaid BIT DEFAULT 0,
    DueDate DATE,
    Description NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (ResidentId) REFERENCES Residents(Id),
    FOREIGN KEY (PaymentTypeId) REFERENCES PaymentTypes(Id)
);

--5 Table Pembayaran
CREATE TABLE Payments (
    Id INT IDENTITY PRIMARY KEY,
    ResidentId INT,
    PaymentDate DATETIME,
    TotalAmount DECIMAL(18,2),
    Discount DECIMAL(18,2) DEFAULT 0,
    Dispensation DECIMAL(18,2) DEFAULT 0,

    ProofFile NVARCHAR(255),
    Status NVARCHAR(20), -- Pending, Approved, Rejected

    ApprovedBy INT NULL,
    ApprovedDate DATETIME NULL,

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (ResidentId) REFERENCES Residents(Id),
    FOREIGN KEY (ApprovedBy) REFERENCES Users(Id)
);

--6 Table DETAIL PEMBAYARAN
CREATE TABLE PaymentDetails (
    Id INT IDENTITY PRIMARY KEY,
    PaymentId INT,
    BillId INT,
    Amount DECIMAL(18,2),

    FOREIGN KEY (PaymentId) REFERENCES Payments(Id),
    FOREIGN KEY (BillId) REFERENCES Bills(Id)
);

--7 Table SETTINGS
CREATE TABLE Settings (
    Id INT IDENTITY PRIMARY KEY,
    KeyName NVARCHAR(50),
    Value NVARCHAR(255)
);

--8 Table LOG NOTIFIKASI
CREATE TABLE NotificationLogs (
    Id INT IDENTITY PRIMARY KEY,
    Recipient NVARCHAR(100),
    Message NVARCHAR(MAX),
    Type NVARCHAR(20),
    Status NVARCHAR(20),
    CreatedAt DATETIME DEFAULT GETDATE()
);

--9 Store Procedure GENERATE TAGIHAN BULANAN OTOMATIS
CREATE PROCEDURE sp_GenerateMonthlyBills
    @Month INT,
    @Year INT,
    @Amount DECIMAL(18,2),
    @DueDate DATE
AS
BEGIN
    INSERT INTO Bills (ResidentId, PaymentTypeId, PeriodMonth, PeriodYear, Amount, DueDate)
    SELECT r.Id, 1, @Month, @Year, @Amount, @DueDate
    FROM Residents r
    WHERE NOT EXISTS (
        SELECT 1 FROM Bills b
        WHERE b.ResidentId = r.Id
        AND b.PeriodMonth = @Month
        AND b.PeriodYear = @Year
    );
END;

--10 HITUNG DENDA OTOMATIS
CREATE PROCEDURE sp_ApplyPenalty
AS
BEGIN
    UPDATE Bills
    SET Penalty = Penalty + 50000
    WHERE IsPaid = 0
    AND DueDate < GETDATE();
END;


--11 Store procedure Proses Pembayaran
CREATE PROCEDURE sp_ProcessPayment
    @ResidentId INT,
    @PaymentDate DATETIME,
    @Discount DECIMAL(18,2),
    @Dispensation DECIMAL(18,2)
AS
BEGIN
    DECLARE @PaymentId INT;

    SELECT @PaymentId = ISNULL(MAX(Id),0)+1 FROM Payments;

    DECLARE @Total DECIMAL(18,2);

    SELECT @Total = SUM(Amount + Penalty)
    FROM Bills
    WHERE ResidentId = @ResidentId
    AND IsPaid = 0;

    INSERT INTO Payments (ResidentId, PaymentDate, TotalAmount, Discount, Dispensation, Status)
    VALUES (@ResidentId, @PaymentDate, @Total, @Discount, @Dispensation, 'Pending');

    SET @PaymentId = SCOPE_IDENTITY();

    INSERT INTO PaymentDetails (PaymentId, BillId, Amount)
    SELECT @PaymentId, Id, Amount + Penalty
    FROM Bills
    WHERE ResidentId = @ResidentId
    AND IsPaid = 0;

    -- Mark as paid
    UPDATE Bills
    SET IsPaid = 1
    WHERE ResidentId = @ResidentId AND IsPaid = 0;
END;


--12 Store procedure APPROVE PEMBAYARAN
CREATE PROCEDURE sp_ApprovePayment
    @PaymentId INT,
    @AdminId INT
AS
BEGIN
    UPDATE Payments
    SET Status = 'Approved',
        ApprovedBy = @AdminId,
        ApprovedDate = GETDATE()
    WHERE Id = @PaymentId;
END;

--13 Store procedure LAPORAN TAGIHAN PER WARGA
CREATE PROCEDURE sp_GetResidentBilling
    @ResidentId INT
AS
BEGIN
    SELECT 
        b.PeriodMonth,
        b.PeriodYear,
        b.Amount,
        b.Penalty,
        b.IsPaid
    FROM Bills b
    WHERE b.ResidentId = @ResidentId
    ORDER BY b.PeriodYear, b.PeriodMonth;
END;

--14 Store procedure LAPORAN TUNGGAKAN
CREATE PROCEDURE sp_GetOutstandingBills
AS
BEGIN
    SELECT 
        r.Name,
        r.Block,
        SUM(b.Amount + b.Penalty) AS TotalOutstanding
    FROM Bills b
    JOIN Residents r ON r.Id = b.ResidentId
    WHERE b.IsPaid = 0
    GROUP BY r.Name, r.Block;
END;

--15 Store procedure REMINDER JATUH TEMPO
CREATE PROCEDURE sp_GetDueBills
AS
BEGIN
    SELECT 
        r.Name,
        r.Phone,
        b.Amount,
        b.DueDate
    FROM Bills b
    JOIN Residents r ON r.Id = b.ResidentId
    WHERE b.IsPaid = 0
    AND DATEDIFF(DAY, GETDATE(), b.DueDate) <= 3;
END;


--16 Store procedure REKAP PEMASUKAN
CREATE PROCEDURE sp_GetMonthlyIncome
AS
BEGIN
    SELECT 
        MONTH(PaymentDate) Month,
        YEAR(PaymentDate) Year,
        SUM(TotalAmount) TotalIncome
    FROM Payments
    WHERE Status = 'Approved'
    GROUP BY YEAR(PaymentDate), MONTH(PaymentDate);
END;


--17 INDEX OPTIMIZATION
CREATE INDEX idx_bills_resident ON Bills(ResidentId);
CREATE INDEX idx_bills_status ON Bills(IsPaid);
CREATE INDEX idx_payment_resident ON Payments(ResidentId);


--contoh pemanggilan store procedure 

db.Database.SqlQuery<dynamic>(
    "EXEC sp_GetOutstandingBills"
).ToList();


