
IF OBJECT_ID('SiteSettings', 'U') IS NULL
BEGIN
    CREATE TABLE SiteSettings
    (
        SiteSettingsId INT IDENTITY(1,1) PRIMARY KEY,

        SiteTitle VARCHAR(200) NOT NULL,
        MetaDescription VARCHAR(500) NULL,
        FaviconUrl VARCHAR(500) NULL,

        FooterText VARCHAR(500) NULL,
        ContactEmail VARCHAR(254) NULL,

        MaintenanceMode BIT NOT NULL
            CONSTRAINT DF_SiteSettings_MaintenanceMode DEFAULT 0,

        IsActive BIT NOT NULL
            CONSTRAINT DF_SiteSettings_IsActive DEFAULT 1,

        CreatedAt DATETIME NOT NULL
            CONSTRAINT DF_SiteSettings_CreatedAt
            DEFAULT GETDATE(),

        UpdatedAt DATETIME NULL
    );
END;
