CREATE PROCEDURE sp_AddDesignation
    @DesignationName NVARCHAR(100)
AS
BEGIN
    INSERT INTO DesignationSPMaster (DesignationName)
    VALUES (@DesignationName);
END
GO

CREATE PROCEDURE sp_GetAllDesignations
AS
BEGIN
    SELECT DesignationId, DesignationName 
    FROM DesignationSPMaster
    ORDER BY DesignationId;
END
GO

CREATE PROCEDURE sp_GetDesignationById
    @DesignationId INT
AS
BEGIN
    SELECT DesignationId, DesignationName 
    FROM DesignationSPMaster 
    WHERE DesignationId = @DesignationId;
END
GO

CREATE PROCEDURE sp_UpdateDesignation
    @DesignationId INT,
    @DesignationName NVARCHAR(100)
AS
BEGIN
    UPDATE DesignationSPMaster
    SET DesignationName = @DesignationName
    WHERE DesignationId = @DesignationId;
END
GO

CREATE PROCEDURE sp_DeleteDesignation
    @DesignationId INT
AS
BEGIN
    DELETE FROM DesignationSPMaster
    WHERE DesignationId = @DesignationId;
END
GO
