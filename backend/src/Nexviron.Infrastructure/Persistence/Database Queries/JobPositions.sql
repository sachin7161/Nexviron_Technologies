
IF OBJECT_ID('JobPositions', 'U') IS NULL
BEGIN
    CREATE TABLE JobPositions
    (
        JobPositionId INT IDENTITY(1,1) PRIMARY KEY,

        Title VARCHAR(200) NOT NULL,

        Slug VARCHAR(220) NOT NULL,

        Department VARCHAR(150) NULL,

        Location VARCHAR(150) NULL,

        EmploymentType VARCHAR(50) NOT NULL
            CONSTRAINT DF_JobPositions_EmploymentType
            DEFAULT 'FullTime',

        WorkMode VARCHAR(50) NOT NULL
            CONSTRAINT DF_JobPositions_WorkMode
            DEFAULT 'OnSite',

        Experience VARCHAR(100) NULL,

        SalaryRange VARCHAR(100) NULL,

        ShortDescription VARCHAR(500) NOT NULL,

        Description VARCHAR(MAX) NOT NULL,

        Requirements VARCHAR(MAX) NULL,

        Responsibilities VARCHAR(MAX) NULL,

        DisplayOrder INT NOT NULL
            CONSTRAINT DF_JobPositions_DisplayOrder DEFAULT 0,

        IsActive BIT NOT NULL
            CONSTRAINT DF_JobPositions_IsActive DEFAULT 1,

        IsDeleted BIT NOT NULL
            CONSTRAINT DF_JobPositions_IsDeleted DEFAULT 0,

        CreatedAt DATETIME2 NOT NULL
            CONSTRAINT DF_JobPositions_CreatedAt
            DEFAULT GETDATE(),

        UpdatedAt DATETIME NULL
    );

    CREATE UNIQUE INDEX UX_JobPositions_Slug
        ON JobPositions(Slug);
END;
