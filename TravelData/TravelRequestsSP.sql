USE TravelApprovalDB;
GO

-- Stored procedure for travel request 
-- Get All Travel Requests
CREATE PROCEDURE sp_GetAllTravelRequests
AS
BEGIN
    SELECT * FROM TravelRequests;
END
GO

----------------
ALTER PROCEDURE sp_GetAllTravelRequests
AS
BEGIN

    SELECT * FROM TravelRequests
    WHERE RowStatus = 'A'
END
GO

-- Get Travel Request By Id
CREATE PROCEDURE sp_GetTravelRequestById
(
    @Id INT
)
AS
BEGIN
    SELECT * FROM TravelRequests
    WHERE Id = @Id;
END
GO

-- Modify 
ALTER PROCEDURE sp_GetTravelRequestById
(
    @Id INT
)
AS
BEGIN

    SELECT *
    FROM TravelRequests
    WHERE Id = @Id
      AND RowStatus = 'A';
END
GO

-- Create Travel Request
CREATE PROCEDURE sp_CreateTravelRequest
(
    @EmployeeId INT,
    @Country VARCHAR(100),
    @TravelStartDate DATE,
    @TravelEndDate DATE,
    @Purpose VARCHAR(500),
    @RiskLevel VARCHAR(20)
)
AS
BEGIN
    INSERT INTO TravelRequests
    (
        EmployeeId, Country, TravelStartDate, TravelEndDate, Purpose, RiskLevel, Status, CreatedDate
    )
    VALUES
    (
        @EmployeeId, @Country, @TravelStartDate, @TravelEndDate, @Purpose, @RiskLevel, 'Submitted', GETDATE()
    );
END
GO

-- Modify CreateTravelRequest SP
ALTER PROCEDURE sp_CreateTravelRequest
(
    @EmployeeId INT,
    @Country VARCHAR(100),
    @TravelStartDate DATE,
    @TravelEndDate DATE,
    @Purpose VARCHAR(500),
    @RiskLevel VARCHAR(20)
)
AS
BEGIN
    INSERT INTO TravelRequests
    (
        EmployeeId, Country, TravelStartDate, TravelEndDate, Purpose, RiskLevel, Status, CreatedDate, RowStatus
    )
    VALUES
    (
        @EmployeeId, @Country, @TravelStartDate, @TravelEndDate, @Purpose, @RiskLevel, 'Submitted', GETDATE(), 'A'
    );

END
GO

-- Update Travel Request
CREATE PROCEDURE sp_UpdateTravelRequest
(
    @Id INT,
    @Country VARCHAR(100),
    @TravelStartDate DATE,
    @TravelEndDate DATE,
    @Purpose VARCHAR(500),
    @RiskLevel VARCHAR(20)
)
AS
BEGIN
    UPDATE TravelRequests
    SET
        Country = @Country,
        TravelStartDate = @TravelStartDate,
        TravelEndDate = @TravelEndDate,
        Purpose = @Purpose,
        RiskLevel = @RiskLevel
    WHERE Id = @Id;
END
GO

-- Update Stored Procedure
ALTER PROCEDURE sp_UpdateTravelRequest
(
    @Id INT,
    @Country VARCHAR(100),
    @TravelStartDate DATE,
    @TravelEndDate DATE,
    @Purpose VARCHAR(500),
    @RiskLevel VARCHAR(20),
    @UpdatedBy INT
)
AS
BEGIN
    UPDATE TravelRequests
    SET
        Country = @Country,
        TravelStartDate = @TravelStartDate,
        TravelEndDate = @TravelEndDate,
        Purpose = @Purpose,
        RiskLevel = @RiskLevel,
        UpdatedBy = @UpdatedBy,
        UpdatedDate = GETDATE()
    WHERE Id = @Id;
END
GO

-- Delete Travel Request
CREATE PROCEDURE sp_DeleteTravelRequest
(
    @Id INT
)
AS
BEGIN
    DELETE FROM TravelRequests
    WHERE Id = @Id;
END
GO

-- Update Delete SP
ALTER PROCEDURE sp_DeleteTravelRequest
(
    @Id INT,
    @UpdatedBy INT
)
AS
BEGIN
    UPDATE TravelRequests
    SET
        RowStatus = 'I',
        UpdatedBy = @UpdatedBy,
        UpdatedDate = GETDATE()
    WHERE Id = @Id;
END
GO


EXEC sp_GetAllTravelRequests;


-- Stored Procedure for Audit Trail Table

CREATE PROCEDURE sp_InsertAuditTrail
(
    @ActionID INT,
    @ActionName VARCHAR(100),
    @UserID INT,
    @RequestID INT,
    @CreatedBy VARCHAR(100)
)
AS
BEGIN
    INSERT INTO AuditTrail
    (
        ActionID, ActionName, UserID, RequestID, CreatedBy,CreatedDate
    )
    VALUES
    (
        @ActionID, @ActionName, @UserID, @RequestID, @CreatedBy, GETDATE()
    );
END
GO