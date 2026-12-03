
IF OBJECT_ID('Enquiries', 'U') IS NULL
BEGIN
    CREATE TABLE Enquiries
    (
        EnquiryId INT IDENTITY(1,1) PRIMARY KEY,

        Name VARCHAR(150) NOT NULL,

        Email VARCHAR(254) NOT NULL,

        Phone VARCHAR(20) NULL,

        CompanyName VARCHAR(150) NULL,

        Subject VARCHAR(200) NOT NULL,

        Message VARCHAR(3000) NOT NULL,

        Status VARCHAR(30) NOT NULL
            CONSTRAINT DF_Enquiries_Status DEFAULT 'New',

        AdminNotes NVARCHAR(2000) NULL,

        IsDeleted BIT NOT NULL
            CONSTRAINT DF_Enquiries_IsDeleted DEFAULT 0,

        CreatedAt DATETIME NOT NULL
            CONSTRAINT DF_Enquiries_CreatedAt DEFAULT GETDATE(),

        UpdatedAt DATETIME NULL
    );
END;
