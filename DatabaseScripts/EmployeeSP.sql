CREATE PROCEDURE sp_GetAllEmployees
AS
BEGIN
    SELECT e.*,
           d.DepartmentName,
           g.DesignationName
    FROM EmployeeSPMaster e
    LEFT JOIN DepartmentSPMaster d ON e.DepartmentId = d.DepartmentId
    LEFT JOIN DesignationSPMaster g ON e.DesignationId = g.DesignationId
    ORDER BY e.EmpId DESC;
END;
GO

CREATE PROCEDURE sp_GetEmployeeById
    @EmpId INT
AS
BEGIN
    SELECT e.*,
           d.DepartmentName,
           g.DesignationName
    FROM EmployeeSPMaster e
    LEFT JOIN DepartmentSPMaster d ON e.DepartmentId = d.DepartmentId
    LEFT JOIN DesignationSPMaster g ON e.DesignationId = g.DesignationId
    WHERE e.EmpId = @EmpId;
END;
GO

CREATE PROCEDURE sp_GetEmployeeByEmail
    @EmailId NVARCHAR(100)
AS
BEGIN
    SELECT e.*,
           d.DepartmentName,
           g.DesignationName
    FROM EmployeeSPMaster e
    LEFT JOIN DepartmentSPMaster d ON e.DepartmentId = d.DepartmentId
    LEFT JOIN DesignationSPMaster g ON e.DesignationId = g.DesignationId
    WHERE e.EmailId = @EmailId;
END;
GO

CREATE PROCEDURE sp_AddEmployee
    @EmpFirstName NVARCHAR(50),
    @EmpMiddleName NVARCHAR(50),
    @EmpLastName NVARCHAR(50),
    @EmailId NVARCHAR(100),
    @BirthDate DATETIME,
    @EmpGender NVARCHAR(20),
    @PhoneNumber NVARCHAR(20),
    @EmployeeAddress NVARCHAR(200),
    @Salary DECIMAL(18,2),
    @EmpStatus BIT,
    @DepartmentId INT,
    @DesignationId INT
AS
BEGIN
    INSERT INTO EmployeeSPMaster
    (EmpFirstName, EmpMiddleName, EmpLastName, EmailId, BirthDate, EmpGender, PhoneNumber, EmployeeAddress, Salary, EmpStatus, DepartmentId, DesignationId)
    VALUES
    (@EmpFirstName, @EmpMiddleName, @EmpLastName, @EmailId, @BirthDate, @EmpGender, @PhoneNumber, @EmployeeAddress, @Salary, @EmpStatus, @DepartmentId, @DesignationId);
END;
GO



CREATE PROCEDURE sp_DeleteEmployee
    @EmpId INT
AS
BEGIN
    DELETE FROM EmployeeSPMaster
    WHERE EmpId = @EmpId;
END;
GO
