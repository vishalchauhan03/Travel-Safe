-- Create Database
CREATE DATABASE TravelApprovalDB;
GO

USE TravelApprovalDB;
GO

-- User Table
CREATE TABLE Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    Role VARCHAR(20) NOT NULL
        CHECK (Role IN ('Employee', 'Manager'))
);


-- TravelRequest Table
CREATE TABLE TravelRequests
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL,
    Country VARCHAR(100) NOT NULL,
    TravelStartDate DATE NOT NULL,
    TravelEndDate DATE NOT NULL,
    Purpose VARCHAR(500) NOT NULL,
    RiskLevel VARCHAR(20) NOT NULL
        CHECK (RiskLevel IN ('Low', 'Medium', 'High')),
    Status VARCHAR(20) NOT NULL DEFAULT 'Submitted'
        CHECK (Status IN ('Submitted', 'Approved', 'Rejected')),

    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_TravelRequests_Users
        FOREIGN KEY (EmployeeId)
        REFERENCES Users(Id),

    CONSTRAINT CHK_TravelDates
        CHECK (TravelEndDate >= TravelStartDate)
);

-- Add some columns in TravelRequests Table
ALTER TABLE TravelRequests
ADD RowStatus VARCHAR(20) NOT NULL
    CONSTRAINT DF_TravelRequests_RowStatus
    DEFAULT 'A';
GO

ALTER TABLE TravelRequests
ADD UpdatedBy INT NULL;
GO

ALTER TABLE TravelRequests
ADD UpdatedDate DATETIME NULL;
GO

-- Update Rowstatus
UPDATE TravelRequests
SET RowStatus = 'A'
WHERE RowStatus = 'Active';

UPDATE TravelRequests
SET RowStatus = 'I'
WHERE RowStatus = 'Inactive';


ALTER TABLE TravelRequests
DROP CONSTRAINT DF_TravelRequests_RowStatus;

ALTER TABLE TravelRequests
ADD CONSTRAINT DF_TravelRequests_RowStatus
DEFAULT 'A' FOR RowStatus;



-- Approval Table
CREATE TABLE Approvals
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RequestId INT NOT NULL,
    ActionBy INT NOT NULL,
    Status VARCHAR(20) NOT NULL
        CHECK (Status IN ('Approved', 'Rejected')),

    Comments VARCHAR(500) NULL,
    ActionDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Approvals_TravelRequests
        FOREIGN KEY (RequestId)
        REFERENCES TravelRequests(Id),

    CONSTRAINT FK_Approvals_Users
        FOREIGN KEY (ActionBy)
        REFERENCES Users(Id)
);


-- Sample Data in Users Table
INSERT INTO Users
(Name, Email, Password, Role)
VALUES
('Rohit Sharma', 'rohit.sharma@company.com', 'Pass@111', 'Manager'),
('Virat Kohli', 'virat.kohli@company.com', 'Pass@122', 'Employee'),
('Rahul', 'rahul@company.com', 'Pass@123', 'Employee');


-- Sample Data in TravelRequest Table
INSERT INTO TravelRequests
( EmployeeId, Country, TravelStartDate, TravelEndDate, Purpose, RiskLevel, Status)
VALUES
(
    1,
    'Germany',
    '2026-09-01',
    '2026-09-07',
    'Client Meeting',
    'Low',
    'Submitted'
),
(
    2,
    'USA',
    '2026-09-15',
    '2026-09-20',
    'Project Workshop',
    'Medium',
    'Submitted'
)


-- Sample Data in Approvals Table
INSERT INTO Approvals
( RequestId, ActionBy, Status, Comments)
VALUES
(
    1, 1,
    'Approved',
    'Approved for workshop participation'
),
(
    2, 1,
    'Rejected',
    'Travel budget not available'
);

select * from TravelRequests;
select * from Users;
select * from Approvals;



-- ExceptionLog Table
CREATE TABLE ExceptionLogs
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ErrorMessage NVARCHAR(MAX),
    StackTrace NVARCHAR(MAX),
    MethodName VARCHAR(200),
    UserName VARCHAR(100),
    LogDate DATETIME DEFAULT GETDATE()
);

select * from ExceptionLogs;


-- Create a Action Master Table
CREATE TABLE ActionMaster
(
    ActionID INT PRIMARY KEY,
    ActionName VARCHAR(100) NOT NULL,
    ActionDescription VARCHAR(500),
    CreatedBy VARCHAR(100),
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedBy VARCHAR(100) NULL,
    UpdatedDate DATETIME NULL
);

-- Insert Data
INSERT INTO ActionMaster
(
    ActionID, ActionName, ActionDescription, CreatedBy
)
VALUES
(
    1, 'Create Travel Request', 'Employee created a new travel request', 'Admin'
),
(
    2, 'Update Travel Request', 'Employee updated travel request details before final approval or rejection', 'Admin'
);

INSERT INTO ActionMaster
(
    ActionID, ActionName, ActionDescription, CreatedBy
)
VALUES
(
    3,
    'Delete Travel Request',
    'Employee deleted a travel request',
    'Admin'
),
(
    4,
    'Approve Travel Request',
    'Manager approved a travel request',
    'Admin'
),
(
    5,
    'Reject Travel Request',
    'Manager rejected a travel request',
    'Admin'
);
INSERT INTO ActionMaster
(
    ActionID, ActionName, ActionDescription, CreatedBy
)
VALUES
(
    6,
    'Login',
    'User logged in',
    'Admin'
),
(
    7,
    'Logout',
    'User logged out',
    'Admin'
);

select * from ActionMaster;


-- Create Audit Trail Table
CREATE TABLE AuditTrail
(
    AuditID INT IDENTITY(1,1) PRIMARY KEY,
    ActionID INT NOT NULL,
    ActionName VARCHAR(100) NOT NULL,
    UserID INT NOT NULL,
    RequestID INT NULL,
    CreatedBy VARCHAR(100) NOT NULL,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_AuditTrail_ActionMaster
    FOREIGN KEY (ActionID)
    REFERENCES ActionMaster(ActionID)
);

select * from AuditTrail;

select * from TravelRequests;
select * from Users;
select * from Approvals;
                        
select * from ExceptionLogs;

select * from ActionMaster;
