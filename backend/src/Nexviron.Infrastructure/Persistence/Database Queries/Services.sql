
IF OBJECT_ID('Services', 'U') IS NULL
BEGIN
    CREATE TABLE Services
    (
        ServiceId INT IDENTITY(1,1) PRIMARY KEY,
		TenantId INT DEFAULT 1,

        Title VARCHAR(150) NOT NULL,

        Slug VARCHAR(180) NOT NULL,

        ShortDescription VARCHAR(500) NULL,

        Description VARCHAR(MAX) NULL,

        IconUrl VARCHAR(100) NULL,

        ImageUrl VARCHAR(500) NULL,

        DisplayOrder INT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,

        UpdatedBy VARCHAR(450) NULL
    );
END;
