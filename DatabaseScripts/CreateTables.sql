CREATE TABLE EmployeeSPMaster
(
    EmpId INT IDENTITY(1,1) PRIMARY KEY,
    EmpFirstName NVARCHAR(50) NOT NULL,
    EmpMiddleName NVARCHAR(50) NULL,
    EmpLastName NVARCHAR(50) NOT NULL,
    EmailId NVARCHAR(100) UNIQUE NOT NULL,
    BirthDate DATETIME NULL,
    EmpGender NVARCHAR(20) NULL,
    PhoneNumber NVARCHAR(20) NULL,
    EmployeeAddress NVARCHAR(200) NULL,
    Salary DECIMAL(18,2) NOT NULL DEFAULT 0,
    EmpStatus BIT NOT NULL DEFAULT 1,
    DepartmentId INT NOT NULL,
    DesignationId INT NOT NULL,
    
    CONSTRAINT FK_EmployeeSP_Department FOREIGN KEY (DepartmentId)
        REFERENCES DepartmentSPMaster(DepartmentId),
    CONSTRAINT FK_EmployeeSP_Designation FOREIGN KEY (DesignationId)
        REFERENCES DesignationSPMaster(DesignationId)
);
