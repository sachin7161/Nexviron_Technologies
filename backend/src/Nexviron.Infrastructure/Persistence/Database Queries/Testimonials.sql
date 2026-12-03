
IF OBJECT_ID('Testimonials', 'U') IS NULL
BEGIN
    CREATE TABLE Testimonials
    (
        TestimonialId INT IDENTITY(1,1) PRIMARY KEY,

        CustomerName VARCHAR(150) NOT NULL,

        Designation VARCHAR(150) NULL,

        CompanyName VARCHAR(150) NULL,

        Review VARCHAR(2000) NOT NULL,

        Rating INT NOT NULL
            CONSTRAINT DF_Testimonials_Rating DEFAULT 5,

        ImageUrl VARCHAR(500) NULL,

        IsApproved BIT NOT NULL
            CONSTRAINT DF_Testimonials_IsApproved DEFAULT 0,

        IsActive BIT NOT NULL
            CONSTRAINT DF_Testimonials_IsActive DEFAULT 1,

        IsDeleted BIT NOT NULL
            CONSTRAINT DF_Testimonials_IsDeleted DEFAULT 0,

        DisplayOrder INT NOT NULL
            CONSTRAINT DF_Testimonials_DisplayOrder DEFAULT 0,

        CreatedAt DATETIME NOT NULL
            CONSTRAINT DF_Testimonials_CreatedAt DEFAULT GETDATE(),

        UpdatedAt DATETIME NULL,

        CONSTRAINT CK_Testimonials_Rating
            CHECK (Rating BETWEEN 1 AND 5)
    );
END;
