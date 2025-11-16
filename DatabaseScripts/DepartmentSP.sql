CREATE PROCEDURE sp_AddDepartment
    @DepartmentName NVARCHAR(100)
AS
BEGIN
    INSERT INTO DepartmentSPMaster (DepartmentName)
    VALUES (@DepartmentName);
END
GO

CREATE PROCEDURE sp_GetAllDepartments
AS
BEGIN
    SELECT DepartmentId, DepartmentName 
    FROM DepartmentSPMaster 
    ORDER BY DepartmentId;
END
GO

CREATE PROCEDURE sp_GetDepartmentById
    @DepartmentId INT
AS
BEGIN
    SELECT DepartmentId, DepartmentName 
    FROM DepartmentSPMaster 
    WHERE DepartmentId = @DepartmentId;
END
GO

CREATE PROCEDURE sp_UpdateDepartment
    @DepartmentId INT,
    @DepartmentName NVARCHAR(100)
AS
BEGIN
    UPDATE DepartmentSPMaster
    SET DepartmentName = @DepartmentName
    WHERE DepartmentId = @DepartmentId;
END
GO

CREATE PROCEDURE sp_DeleteDepartment
    @DepartmentId INT
AS
BEGIN
    DELETE FROM DepartmentSPMaster
    WHERE DepartmentId = @DepartmentId;
END
GO
