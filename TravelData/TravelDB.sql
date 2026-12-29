Create Database TravelDB;

Use TravelDB;

-- User Table
CREATE TABLE Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    Role VARCHAR(20) NOT NULL
);


-- TravelRequests Table
CREATE TABLE TravelRequests
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL,
    Country VARCHAR(100) NOT NULL,
    TravelStartDate DATE NOT NULL,
    TravelEndDate DATE NOT NULL,
    Purpose VARCHAR(500) NOT NULL,
    RiskLevel VARCHAR(20) NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Submitted',
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_TravelRequests_Users
        FOREIGN KEY(EmployeeId)
        REFERENCES Users(Id)
);

-- Approvals Table
CREATE TABLE Approvals
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RequestId INT NOT NULL,
    ActionBy INT NOT NULL,
    Status VARCHAR(20) NOT NULL,
    Comments VARCHAR(500),
    ActionDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Approvals_Request
        FOREIGN KEY(RequestId)
        REFERENCES TravelRequests(Id),

    CONSTRAINT FK_Approvals_Manager
        FOREIGN KEY(ActionBy)
        REFERENCES Users(Id)
);



-- Sample Data in Users Table
INSERT INTO Users
(Name, Email, Password, Role)
VALUES
('Aditya Singh', 'aditya.singh@company.com', 'Pass@123', 'Employee'),
('Rohit Sharma', 'rohit.sharma@company.com', 'Pass@123', 'Employee'),
('Virat Kohli', 'virat.kohli@company.com', 'Pass@123', 'Employee'),
('Rahul', 'rahul@company.com', 'Pass@123', 'Employee');

INSERT INTO Users
(Name, Email, Password, Role)
VALUES
('Vishal Chauhan', 'vishal.chauhan@company.com', 'Pass@123', 'Manager')


-- In TravelRequest Table, this is submitted requests data
INSERT INTO TravelRequests
(EmployeeId, Country, TravelStartDate, TravelEndDate, Purpose, RiskLevel, Status)
VALUES
(3, 'Germany',
 '2026-09-15',
 '2026-09-22',
 'Client Meeting and Product Demo',
 'Low',
 'Submitted'),

(3, 'Singapore',
 '2026-09-18',
 '2026-09-23',
 'Technical Workshop',
 'Low',
 'Submitted'),

(4, 'Japan',
 '2026-10-05',
 '2026-10-12',
 'Project Kickoff Meeting',
 'Medium',
 'Submitted');

 select * from Users;
 select * from TravelRequests;

 -- In TravelRequest Table, this is Approved requests data
INSERT INTO TravelRequests
(EmployeeId, Country, TravelStartDate, TravelEndDate, Purpose, RiskLevel, Status)
VALUES
(3, 'Germany',
 '2026-09-15',
 '2026-09-22',
 'Client Meeting and Product Demo',
 'Low',
 'Approved'),

(4, 'Japan',
 '2026-10-05',
 '2026-10-12',
 'Project Kickoff Meeting',
 'Medium',
 'Approved');


-- Sample Data in Approvals Table
INSERT INTO Approvals
(RequestId, ActionBy, Status, Comments)
VALUES
(4, 5,
 'Approved',
 'Business travel approved. Budget verified.'),

(6, 5,
 'Approved',
 'Approved as per project requirement.');


 select * from Approvals;
 select * from Users;
 select * from TravelRequests;