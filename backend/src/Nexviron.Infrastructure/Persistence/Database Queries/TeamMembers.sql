
IF OBJECT_ID('TeamMembers', 'U') IS NULL
BEGIN
    CREATE TABLE TeamMembers
    (
        TeamMemberId INT IDENTITY(1,1) PRIMARY KEY,

        FullName VARCHAR(150) NOT NULL,

        Designation VARCHAR(150) NOT NULL,

        ShortBio VARCHAR(1000) NULL,

        Email VARCHAR(254) NULL,

        LinkedInUrl VARCHAR(500) NULL,

        GitHubUrl VARCHAR(500) NULL,

        ImageUrl VARCHAR(500) NULL,

        DisplayOrder INT NOT NULL
            CONSTRAINT DF_TeamMembers_DisplayOrder DEFAULT 0,

        IsActive BIT NOT NULL
            CONSTRAINT DF_TeamMembers_IsActive DEFAULT 1,

        IsDeleted BIT NOT NULL
            CONSTRAINT DF_TeamMembers_IsDeleted DEFAULT 0,

        CreatedAt DATETIME2 NOT NULL
            CONSTRAINT DF_TeamMembers_CreatedAt DEFAULT GETDATE(),

        UpdatedAt DATETIME2 NULL
    );
END;
