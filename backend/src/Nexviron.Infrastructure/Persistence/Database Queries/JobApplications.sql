
IF OBJECT_ID('JobApplications', 'U') IS NULL
BEGIN
    CREATE TABLE JobApplications
    (
        JobApplicationId INT IDENTITY(1,1) PRIMARY KEY,

        JobPositionId INT NOT NULL,

        ApplicantName VARCHAR(150) NOT NULL,

        Email VARCHAR(254) NOT NULL,

        Phone VARCHAR(20) NOT NULL,

        CoverLetter VARCHAR(3000) NULL,

        ResumeFileName VARCHAR(255) NOT NULL,

        Status VARCHAR(30) NOT NULL
            CONSTRAINT DF_JobApplications_Status DEFAULT 'Submitted',

        AdminNotes VARCHAR(2000) NULL,

        IsDeleted BIT NOT NULL
            CONSTRAINT DF_JobApplications_IsDeleted DEFAULT 0,

        AppliedAt DATETIME NOT NULL
            CONSTRAINT DF_JobApplications_AppliedAt
            DEFAULT GETDATE(),

        UpdatedAt DATETIME NULL
    );
END;
