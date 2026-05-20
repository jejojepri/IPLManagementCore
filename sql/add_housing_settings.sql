-- Script: add_housing_settings.sql
-- Adds Settings keys for community name, address parts, and logo path if they do not already exist

IF OBJECT_ID('dbo.Settings', 'U') IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.Settings WHERE KeyName = 'CommunityName')
    BEGIN
        INSERT INTO dbo.Settings (KeyName, Value) VALUES ('CommunityName', '');
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Settings WHERE KeyName = 'CommunityAddressStreet')
    BEGIN
        INSERT INTO dbo.Settings (KeyName, Value) VALUES ('CommunityAddressStreet', '');
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Settings WHERE KeyName = 'CommunityAddressKelurahan')
    BEGIN
        INSERT INTO dbo.Settings (KeyName, Value) VALUES ('CommunityAddressKelurahan', '');
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Settings WHERE KeyName = 'CommunityAddressKecamatan')
    BEGIN
        INSERT INTO dbo.Settings (KeyName, Value) VALUES ('CommunityAddressKecamatan', '');
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Settings WHERE KeyName = 'CommunityAddressCity')
    BEGIN
        INSERT INTO dbo.Settings (KeyName, Value) VALUES ('CommunityAddressCity', '');
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Settings WHERE KeyName = 'CommunityAddressProvince')
    BEGIN
        INSERT INTO dbo.Settings (KeyName, Value) VALUES ('CommunityAddressProvince', '');
    END

    IF NOT EXISTS (SELECT 1 FROM dbo.Settings WHERE KeyName = 'CommunityLogoPath')
    BEGIN
        INSERT INTO dbo.Settings (KeyName, Value) VALUES ('CommunityLogoPath', '/uploads/logos/default-logo.png');
    END
END
ELSE
BEGIN
    PRINT 'Table dbo.Settings does not exist. Run the migration or create Settings table first.';
END
