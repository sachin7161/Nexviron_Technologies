
IF OBJECT_ID('Projects', 'U') IS NULL
BEGIN
    CREATE TABLE Projects
    (
        ProjectId INT IDENTITY(1,1) PRIMARY KEY,

        Title VARCHAR(150) NOT NULL,

        Slug VARCHAR(180) NOT NULL,

        ShortDescription VARCHAR(500) NULL,

        Description VARCHAR(MAX) NULL,

        ClientName VARCHAR(150) NULL,

        ProjectUrl VARCHAR(500) NULL,

        ImageUrl VARCHAR(500) NULL,

        DisplayOrder INT NOT NULL DEFAULT 0,

        IsFeatured BIT NOT NULL DEFAULT 0,

        IsActive BIT NOT NULL DEFAULT 1,

        IsDeleted BIT NOT NULL DEFAULT 0,

        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

        CreatedBy VARCHAR(450) NULL,

        UpdatedAt DATETIME NULL,

        UpdatedBy VARCHAR(450) NULL,

        CONSTRAINT UQ_Projects_Slug UNIQUE (Slug)
    );
END;
