-- Create Database (Run this first if database doesn't exist)
-- CREATE DATABASE MOM_Database;
-- GO

-- USE MOM_Database;
-- GO

-- Create Users Table for Authentication
CREATE TABLE MOM_Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Email NVARCHAR(50) NOT NULL,
    Created DATETIME DEFAULT GETDATE()
);
GO

-- Insert a default admin user (password: admin123)
-- Password is hashed using SHA256
INSERT INTO MOM_Users (Username, Password, Email, Created)
VALUES ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'admin@example.com', GETDATE());
GO

-- Create Alerts Table
CREATE TABLE MOM_Alerts (
    AlertID INT IDENTITY(1,1) PRIMARY KEY,
    AlertTitle NVARCHAR(100) NOT NULL,
    AlertMessage NVARCHAR(500) NOT NULL,
    AlertType NVARCHAR(20) NOT NULL DEFAULT 'Info',
    IsRead BIT NOT NULL DEFAULT 0,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL
);
GO

-- Create all other tables
CREATE TABLE MOM_MeetingType (
    MeetingTypeID INT IDENTITY(1,1) PRIMARY KEY,
    MeetingTypeName NVARCHAR(100) NOT NULL,
    Remarks NVARCHAR(100) NOT NULL,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL
);
GO

CREATE TABLE MOM_Department (
    DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL
);
GO

CREATE TABLE MOM_MeetingVenue (
    MeetingVenueID INT IDENTITY(1,1) PRIMARY KEY,
    MeetingVenueName NVARCHAR(100) NOT NULL,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL
);
GO

CREATE TABLE MOM_Meetings (
    MeetingID INT IDENTITY(1,1) PRIMARY KEY,
    MeetingDate DATETIME NOT NULL,
    MeetingVenueID INT NOT NULL,
    MeetingTypeID INT NOT NULL,
    DepartmentID INT NOT NULL,
    MeetingDescription NVARCHAR(250) NULL,
    DocumentPath NVARCHAR(250) NULL,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL,
    IsCancelled BIT NULL,
    CancellationDateTime DATETIME NULL,
    CancellationReason NVARCHAR(250) NULL,
    CONSTRAINT FK_Meetings_Venue 
        FOREIGN KEY (MeetingVenueID) REFERENCES MOM_MeetingVenue(MeetingVenueID),
    CONSTRAINT FK_Meetings_Type 
        FOREIGN KEY (MeetingTypeID) REFERENCES MOM_MeetingType(MeetingTypeID),
    CONSTRAINT FK_Meetings_Department
        FOREIGN KEY (DepartmentID) REFERENCES MOM_Department(DepartmentID)
);
GO

CREATE TABLE MOM_Staff (
    StaffID INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentID INT NOT NULL,
    StaffName NVARCHAR(50) NOT NULL,
    MobileNo NVARCHAR(20) NOT NULL,
    EmailAddress NVARCHAR(50) NOT NULL,
    Remarks NVARCHAR(250) NULL,
    Created DATETIME NOT NULL DEFAULT GETDATE(),
    Modified DATETIME NOT NULL,
    CONSTRAINT FK_Staff_Department
        FOREIGN KEY (DepartmentID) REFERENCES MOM_Department(DepartmentID)
);
GO

CREATE TABLE MOM_MeetingMember (
    MeetingMemberID INT IDENTITY(1,1) PRIMARY KEY,
    MeetingID INT NOT NULL,
    StaffID INT NOT NULL,
    IsPresent BIT NOT NULL,
    Remarks NVARCHAR(250) NULL,
    Created DATETIME NOT NULL DEFAULT GETDATE(),
    Modified DATETIME NOT NULL,
    CONSTRAINT FK_MeetingMember_Meeting
        FOREIGN KEY (MeetingID) REFERENCES MOM_Meetings(MeetingID),
    CONSTRAINT FK_MeetingMember_Staff
        FOREIGN KEY (StaffID) REFERENCES MOM_Staff(StaffID)
);
GO
