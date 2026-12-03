
IF OBJECT_ID('Technologies', 'U') IS NULL
BEGIN
    CREATE TABLE Technologies
    (
        TechnologyId INT IDENTITY(1,1) PRIMARY KEY,

        Name VARCHAR(100) NOT NULL,

        Slug VARCHAR(120) NOT NULL,

        Description VARCHAR(500) NULL,

        IconUrl VARCHAR(500) NULL,

        DisplayOrder INT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,

        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT UQ_Technologies_Slug UNIQUE (Slug)
    );
END;
