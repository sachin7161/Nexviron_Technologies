
IF OBJECT_ID('BusinessProfile', 'U') IS NULL
BEGIN
    CREATE TABLE BusinessProfile
    (
        BusinessProfileId INT IDENTITY(1,1) PRIMARY KEY,

        CompanyName VARCHAR(200) NOT NULL,
        Tagline VARCHAR(300) NULL,
        Description NVARCHAR(MAX) NULL,

        LogoUrl VARCHAR(500) NULL,

        ContactEmail VARCHAR(254) NULL,
        ContactPhone VARCHAR(30) NULL,
        AlternatePhone VARCHAR(30) NULL,

        Address VARCHAR(500) NULL,
        City VARCHAR(100) NULL,
        State VARCHAR(100) NULL,
        Country VARCHAR(100) NULL,
        PostalCode VARCHAR(20) NULL,

        WebsiteUrl VARCHAR(500) NULL,
        LinkedInUrl VARCHAR(500) NULL,
        FacebookUrl VARCHAR(500) NULL,
        InstagramUrl VARCHAR(500) NULL,
        GitHubUrl VARCHAR(500) NULL,

        IsActive BIT NOT NULL
            CONSTRAINT DF_BusinessProfile_IsActive DEFAULT 1,

        CreatedAt DATETIME NOT NULL
            CONSTRAINT DF_BusinessProfile_CreatedAt
            DEFAULT GETDATE(),

        UpdatedAt DATETIME NULL
    );
END;
