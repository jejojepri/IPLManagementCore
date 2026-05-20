-- Script: create_housinginfo_table.sql
-- Creates a dedicated HousingInfo table to store community metadata (alternative to Settings key/value)

IF OBJECT_ID('dbo.HousingInfo', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HousingInfo
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(250) NOT NULL,
        Street NVARCHAR(500) NULL,
        Kelurahan NVARCHAR(250) NULL,
        Kecamatan NVARCHAR(250) NULL,
        City NVARCHAR(250) NULL,
        Province NVARCHAR(250) NULL,
        LogoPath NVARCHAR(500) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAt DATETIME2 NULL
    );
END

-- Optional: seed a default row if table empty
IF NOT EXISTS (SELECT 1 FROM dbo.HousingInfo)
BEGIN
    INSERT INTO dbo.HousingInfo (Name, Street, Kelurahan, Kecamatan, City, Province, LogoPath)
    VALUES ('', '', '', '', '', '', '/uploads/logos/default-logo.png');
END
