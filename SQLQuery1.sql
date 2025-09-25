-- Create Database
CREATE DATABASE cmsv2025db;
GO

USE cmsv2025db;
GO

-- Create Tables
CREATE TABLE TblRole (
    RoleId INT PRIMARY KEY IDENTITY(1,1),
    RoleName VARCHAR(50) NOT NULL,
    IsActive BIT DEFAULT 1
);

CREATE TABLE TblUser (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    FullName VARCHAR(100) NOT NULL,
    Gender VARCHAR(10),
    JoiningDate DATE,
    MobileNumber VARCHAR(15),
    UserName VARCHAR(50) UNIQUE NOT NULL,
    Password VARCHAR(255) NOT NULL,
    RoleId INT,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (RoleId) REFERENCES TblRole(RoleId)
);

CREATE TABLE TblSpecialization (
    SpecializationId INT PRIMARY KEY IDENTITY(1,1),
    SpecializationName VARCHAR(100) NOT NULL,
    IsActive BIT DEFAULT 1
);

CREATE TABLE TblMembership (
    MembershipId INT PRIMARY KEY IDENTITY(1,1),
    MembershipType VARCHAR(50),
    IsActive BIT DEFAULT 1
);

CREATE TABLE TblPatient (
    PatientId INT PRIMARY KEY IDENTITY(1,1),
    PatientName VARCHAR(100) NOT NULL,
    DateOfBirth DATE,
    Gender VARCHAR(10),
    MobileNumber VARCHAR(15),
    Address VARCHAR(255),
    BloodGroup VARCHAR(10),
    Email NVARCHAR(100),
    MembershipId INT,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (MembershipId) REFERENCES TblMembership(MembershipId)
);

CREATE TABLE TblDoctor (
    DoctorId INT PRIMARY KEY IDENTITY(1,1),
    ConsultationFee DECIMAL(10,2),
    SpecializationId INT,
    UserId INT,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (SpecializationId) REFERENCES TblSpecialization(SpecializationId),
    FOREIGN KEY (UserId) REFERENCES TblUser(UserId)
);

CREATE TABLE TblAppointment (
    AppointmentId INT PRIMARY KEY IDENTITY(1,1),
    AppointmentDate DATETIME NOT NULL,
    TokenNumber INT,
    ConsultationStatus VARCHAR(50) DEFAULT 'Scheduled',
    PatientId INT,
    DoctorId INT,
    UserId INT,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (PatientId) REFERENCES TblPatient(PatientId),
    FOREIGN KEY (DoctorId) REFERENCES TblDoctor(DoctorId),
    FOREIGN KEY (UserId) REFERENCES TblUser(UserId)
);

CREATE TABLE TblConsultation (
    ConsultationId INT PRIMARY KEY IDENTITY(1,1),
    Symptoms VARCHAR(255),
    Diagnosis VARCHAR(255),
    Notes VARCHAR(500),
    CreatedDate DATETIME DEFAULT GETDATE(),
    AppointmentId INT,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (AppointmentId) REFERENCES TblAppointment(AppointmentId)
);

CREATE TABLE TblMedicine (
    MedicineId INT PRIMARY KEY IDENTITY(1,1),
    MedicineName VARCHAR(100) NOT NULL,
    IsActive BIT DEFAULT 1
);

CREATE TABLE TblMedPrescription (
    MedicinePrescriptionId INT PRIMARY KEY IDENTITY(1,1),
    MedicineId INT,
    Dosage VARCHAR(50),
    Duration VARCHAR(50),
    AppointmentId INT,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (MedicineId) REFERENCES TblMedicine(MedicineId),
    FOREIGN KEY (AppointmentId) REFERENCES TblAppointment(AppointmentId)
);

CREATE TABLE TblLabTestCategory (
    LabTestCategoryId INT PRIMARY KEY IDENTITY(1,1),
    LabTestCategoryName VARCHAR(100) NOT NULL,
    IsActive BIT DEFAULT 1
);

CREATE TABLE TblLabTest (
    LabTestId INT PRIMARY KEY IDENTITY(1,1),
    TestName VARCHAR(100) NOT NULL,
    LabTestCategoryId INT,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (LabTestCategoryId) REFERENCES TblLabTestCategory(LabTestCategoryId)
);

CREATE TABLE TblLabPrescription (
    LabTestPrescriptionId INT PRIMARY KEY IDENTITY(1,1),
    LabTestId INT,
    LabTestValue VARCHAR(100),
    CreatedDate DATETIME DEFAULT GETDATE(),
    Remarks VARCHAR(255),
    AppointmentId INT,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (LabTestId) REFERENCES TblLabTest(LabTestId),
    FOREIGN KEY (AppointmentId) REFERENCES TblAppointment(AppointmentId)
);

CREATE TABLE TblMedicineStock (
    MedicineStockId INT PRIMARY KEY IDENTITY(1,1),
    MedicineId INT,
    StockInHand INT NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (MedicineId) REFERENCES TblMedicine(MedicineId)
);

CREATE TABLE TblDoctorSpecialization (
    DoctorSpecializationId INT PRIMARY KEY IDENTITY(1,1),
    DoctorId INT NOT NULL,
    SpecializationId INT NOT NULL,
    Qualification VARCHAR(100) NOT NULL, 
    AwardedYear INT,                     
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (DoctorId) REFERENCES TblDoctor(DoctorId),
    FOREIGN KEY (SpecializationId) REFERENCES TblSpecialization(SpecializationId)
);

CREATE TABLE PatientHistory (
    HistoryId INT PRIMARY KEY IDENTITY(1,1),
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    VisitDate DATETIME NOT NULL DEFAULT GETDATE(),
    Diagnosis NVARCHAR(500) NULL,
    Notes NVARCHAR(MAX) NULL,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (PatientId) REFERENCES TblPatient(PatientId),
    FOREIGN KEY (DoctorId) REFERENCES TblDoctor(DoctorId)
);

-- Insert Data
INSERT INTO TblRole (RoleName, IsActive) VALUES
('Admin', 1),
('Receptionist', 1),
('Doctor', 1);

INSERT INTO TblUser (FullName, Gender, JoiningDate, MobileNumber, UserName, Password, RoleId, IsActive) VALUES
('System Administrator', 'Male', '2025-01-01', '9000000000', 'admin', 'Admin@123', 1, 1),
('Reception Staff', 'Female', '2025-09-01', '9876543210', 'reception', 'Rec@123', 2, 1),
('Dr. Abhiram vs', 'Male', '2025-09-01', '9123456780', 'doctor1', 'Doc1@123', 3, 1),
('Dr. Edwin Santosh', 'Male', '2025-09-08', '9123456120', 'doctor2', 'Doc2@123', 3, 1),
('Dr. Anson', 'Male', '2025-05-01', '9263456780', 'doctor3', 'Doc3@123', 3, 1);




INSERT INTO TblSpecialization (SpecializationName, IsActive) VALUES
('Cardiology', 1),
('Orthopedics', 1),
('Dermatology', 1),
('General Medicine', 1),
('Pediatrics', 1);

INSERT INTO TblMembership (MembershipType, IsActive) VALUES
('Regular', 1),
('Premium', 1),
('Gold', 1),
('Platinum', 1);

INSERT INTO TblDoctor (ConsultationFee, SpecializationId, UserId, IsActive) VALUES
(500.00, 1, 3, 1),  -- Dr. Abhiram vs - Cardiology
(400.00, 2, 4, 1),  -- Dr. Roy Raj - Orthopedics
(300.00, 3, 5, 1);  -- Dr. jasmine - Dermatology

INSERT INTO TblPatient (PatientName, DateOfBirth, Gender, MobileNumber, Address, BloodGroup, Email, MembershipId, IsActive) VALUES
('John Doe', '1985-03-15', 'Male', '9876543210', '123 Main St, City', 'O+', 'john.doe@email.com', 1, 1),
('Jane Smith', '1990-07-22', 'Female', '8765432109', '456 Oak Ave, Town', 'A-', 'jane.smith@email.com', 2, 1),
('Robert Johnson', '1978-11-30', 'Male', '7654321098', '789 Pine Rd, Village', 'B+', 'robert.j@email.com', 3, 1);

INSERT INTO TblAppointment (AppointmentDate, TokenNumber, ConsultationStatus, PatientId, DoctorId, UserId, IsActive) VALUES
('2025-09-18 10:00:00', 1, 'Scheduled', 1, 1, 2, 1),
('2025-09-18 11:00:00', 2, 'Scheduled', 2, 2, 2, 1),
('2025-09-19 09:30:00', 1, 'Scheduled', 3, 3, 2, 1);

INSERT INTO PatientHistory (PatientId, DoctorId, VisitDate, Diagnosis, Notes) VALUES
(1, 1, '2025-09-10', 'Common Cold', 'Patient advised rest and hydration'),
(1, 1, '2025-08-15', 'Fever', 'Prescribed paracetamol'),
(2, 2, '2025-09-05', 'Back Pain', 'Recommended physiotherapy');

INSERT INTO TblMedicine (MedicineName, IsActive) VALUES
('Paracetamol', 1),
('Amoxicillin', 1),
('Ibuprofen', 1),
('Cetirizine', 1);

INSERT INTO TblMedicineStock (MedicineId, StockInHand, IsActive) VALUES
(1, 100, 1),
(2, 50, 1),
(3, 75, 1),
(4, 60, 1);

-- Create Stored Procedures
CREATE PROCEDURE sp_ReturnRoleId
    @UserName NVARCHAR(30),
    @Password NVARCHAR(225),
    @RoleId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT @RoleId = RoleId
    FROM TblUser
    WHERE UserName = @UserName
      AND Password = @Password
      AND IsActive = 1;
END;
GO

CREATE PROCEDURE sp_RegisterPatient
    @PatientName NVARCHAR(100),
    @DateOfBirth DATE = NULL,
    @Gender NVARCHAR(10),
    @MobileNumber NVARCHAR(15),
    @Address NVARCHAR(200),
    @BloodGroup NVARCHAR(10),
    @Email NVARCHAR(100),
    @MembershipId INT = NULL,
    @PatientId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO TblPatient (PatientName, DateOfBirth, Gender, MobileNumber, Address, BloodGroup, Email, MembershipId, IsActive)
    VALUES (@PatientName, @DateOfBirth, @Gender, @MobileNumber, @Address, @BloodGroup, @Email, @MembershipId, 1);
    SET @PatientId = SCOPE_IDENTITY();
END;
GO

CREATE PROCEDURE sp_UpdatePatient
    @PatientId INT,
    @PatientName VARCHAR(100),
    @DateOfBirth DATE,
    @Gender VARCHAR(10),
    @MobileNumber VARCHAR(15),
    @Address VARCHAR(255),
    @BloodGroup VARCHAR(10),
    @Email NVARCHAR(100),
    @MembershipId INT,
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE TblPatient
    SET PatientName = @PatientName,
        DateOfBirth = @DateOfBirth,
        Gender = @Gender,
        MobileNumber = @MobileNumber,
        Address = @Address,
        BloodGroup = @BloodGroup,
        Email = @Email,
        MembershipId = @MembershipId,
        IsActive = @IsActive
    WHERE PatientId = @PatientId;
END;
GO

CREATE PROCEDURE sp_GetAllPatients
AS
BEGIN
    SELECT p.PatientId, p.PatientName, p.DateOfBirth, p.Gender, p.MobileNumber, 
           p.Address, p.BloodGroup, p.Email, p.MembershipId, p.IsActive, m.MembershipType
    FROM TblPatient p
    LEFT JOIN TblMembership m ON p.MembershipId = m.MembershipId
    WHERE p.IsActive = 1;
END;
GO

CREATE PROCEDURE sp_GetPatientById
    @PatientId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT PatientId, PatientName, DateOfBirth, Gender, MobileNumber, 
           Address, BloodGroup, Email, MembershipId, IsActive
    FROM TblPatient
    WHERE PatientId = @PatientId;
END;
GO

CREATE PROCEDURE sp_GetAllDoctors
AS
BEGIN
    SELECT d.DoctorId, u.FullName AS DoctorName, s.SpecializationName AS Specialization, d.ConsultationFee, d.IsActive
    FROM TblDoctor d
    JOIN TblUser u ON d.UserId = u.UserId
    JOIN TblSpecialization s ON d.SpecializationId = s.SpecializationId
    WHERE d.IsActive = 1;
END;
GO

CREATE PROCEDURE sp_ScheduleAppointment
    @PatientId INT,
    @DoctorId INT,
    @AppointmentDate DATETIME,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @TokenNumber INT;
    SELECT @TokenNumber = ISNULL(MAX(TokenNumber), 0) + 1
    FROM TblAppointment
    WHERE CAST(AppointmentDate AS DATE) = CAST(@AppointmentDate AS DATE)
      AND DoctorId = @DoctorId;

    INSERT INTO TblAppointment (AppointmentDate, TokenNumber, ConsultationStatus, PatientId, DoctorId, UserId, IsActive)
    VALUES (@AppointmentDate, @TokenNumber, 'Scheduled', @PatientId, @DoctorId, @UserId, 1);

    SELECT SCOPE_IDENTITY() AS NewAppointmentId, @TokenNumber AS TokenNumber;
END;
GO

CREATE PROCEDURE sp_GetAllAppointments
AS
BEGIN
    SELECT a.AppointmentId, a.AppointmentDate, a.TokenNumber, a.ConsultationStatus,
           a.PatientId, a.DoctorId, a.UserId, a.IsActive,
           p.PatientName, u.FullName AS DoctorName, s.SpecializationName AS Specialization
    FROM TblAppointment a
    JOIN TblPatient p ON a.PatientId = p.PatientId
    JOIN TblDoctor d ON a.DoctorId = d.DoctorId
    JOIN TblUser u ON d.UserId = u.UserId
    JOIN TblSpecialization s ON d.SpecializationId = s.SpecializationId
    WHERE a.IsActive = 1
    ORDER BY a.AppointmentDate;
END;
GO

CREATE PROCEDURE sp_GetPatientHistory
    @PatientId INT
AS
BEGIN
    SELECT h.HistoryId, h.PatientId, h.DoctorId, h.VisitDate, h.Diagnosis, h.Notes,
           p.PatientName, u.FullName AS DoctorName
    FROM PatientHistory h
    JOIN TblPatient p ON h.PatientId = p.PatientId
    JOIN TblDoctor d ON h.DoctorId = d.DoctorId
    JOIN TblUser u ON d.UserId = u.UserId
    WHERE h.PatientId = @PatientId AND h.IsActive = 1
    ORDER BY h.VisitDate DESC;
END;
GO

CREATE PROCEDURE sp_ValidateLogin
    @UserName NVARCHAR(50),
    @Password NVARCHAR(255)
AS
BEGIN
    SELECT u.UserId, u.FullName, u.UserName, r.RoleName, r.RoleId
    FROM TblUser u
    INNER JOIN TblRole r ON u.RoleId = r.RoleId
    WHERE u.UserName = @UserName 
    AND u.Password = @Password
    AND u.IsActive = 1;
END;
GO

-- Verification Queries
SELECT 'Roles' AS TableName, * FROM TblRole;
SELECT 'Users' AS TableName, UserId, FullName, UserName, RoleId, IsActive FROM TblUser;
SELECT 'Doctors' AS TableName, d.DoctorId, u.FullName, s.SpecializationName FROM TblDoctor d
JOIN TblUser u ON d.UserId = u.UserId
JOIN TblSpecialization s ON d.SpecializationId = s.SpecializationId;
SELECT 'Patients' AS TableName, * FROM TblPatient;
SELECT 'Appointments' AS TableName, * FROM TblAppointment;

PRINT 'Database cmsv2025db created successfully with sample data!';
PRINT 'Test Login Credentials:';
PRINT 'Admin: username=admin, password=Admin@123';
PRINT 'Reception: username=reception, password=Rec@123';
PRINT 'Doctor: username=doctor1, password=Doc1@123';

USE cmsv2025db;
GO

-- receptionist password
UPDATE TblUser 
SET Password = 'Reception@123' 
WHERE UserName = 'reception';
GO

-- Verify the change
SELECT UserId, FullName, UserName, Password, RoleId 
FROM TblUser 
WHERE UserName = 'reception';
GO


CREATE PROCEDURE sp_AddAppointment
    @PatientId INT,
    @DoctorId INT,
    @AppointmentDate DATE,
    @TokenNumber INT,
    @ConsultationStatus NVARCHAR(50),
    @UserId INT,
    @IsActive BIT
AS
BEGIN
    INSERT INTO TblAppointment
    (PatientId, DoctorId, AppointmentDate, TokenNumber, ConsultationStatus, UserId, IsActive)
    VALUES
    (@PatientId, @DoctorId, @AppointmentDate, @TokenNumber, @ConsultationStatus, @UserId, @IsActive);

    -- Return the newly created AppointmentId
    SELECT SCOPE_IDENTITY() AS AppointmentId;
END


CREATE PROCEDURE sp_GetPatientByMobile
    @MobileNumber NVARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.PatientId,
        p.PatientName,
        p.DateOfBirth,
        p.Gender,
        p.MobileNumber,
        p.Address,
        p.BloodGroup,
        p.Email,
        p.MembershipId,
        p.IsActive,
        m.MembershipType
    FROM TblPatient p
    LEFT JOIN TblMembership m ON p.MembershipId = m.MembershipId
    WHERE p.MobileNumber = @MobileNumber
    AND p.IsActive = 1;
END;
USE cmsv2025db;
GO

-- Update passwords for both doctors
UPDATE TblUser 
SET Password = 'Doctor@123' 
WHERE UserName IN ('abhiram','edwin', 'anson');
GO

-- Update UserName for Dr. Abhiram
UPDATE TblUser
SET UserName = 'abhiram'
WHERE UserName = 'doctor1';

-- Update UserName for Dr. Edwin (previously doctor2)
UPDATE TblUser
SET UserName = 'edwin'
WHERE UserName = 'doctor2';

-- Update UserName for Dr. Anson (previously doctor3)
UPDATE TblUser
SET UserName = 'anson'
WHERE UserName = 'doctor3';

-- Verify the changes
SELECT UserId, FullName, UserName, Password, RoleId 
FROM TblUser 
WHERE UserName IN ('abhiram', 'edwin', 'anson')
ORDER BY UserName;
GO


-- Get today's appointments for a doctor
CREATE PROCEDURE sp_GetTodaysAppointmentsByDoctorId
    @DoctorId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        a.AppointmentId,
        a.AppointmentDate,
        a.TokenNumber,
        a.ConsultationStatus,
        p.PatientId,
        p.PatientName,
        p.MobileNumber,
        p.Gender
    FROM TblAppointment a
    INNER JOIN TblPatient p ON a.PatientId = p.PatientId
    WHERE a.DoctorId = @DoctorId
    AND CAST(a.AppointmentDate AS DATE) = CAST(GETDATE() AS DATE)
    AND a.IsActive = 1
    AND p.IsActive = 1
    ORDER BY a.TokenNumber ASC;
END;
GO

-- Get appointment details with consultation information
CREATE PROCEDURE sp_GetAppointmentDetails
    @AppointmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        a.AppointmentId,
        a.AppointmentDate,
        a.TokenNumber,
        a.ConsultationStatus,
        p.PatientId,
        p.PatientName,
        p.DateOfBirth,
        p.Gender,
        p.MobileNumber,
        p.Address,
        p.BloodGroup,
        p.Email,
        u.FullName AS DoctorName,
        s.SpecializationName AS Specialization,
        d.ConsultationFee,
        c.Symptoms,
        c.Diagnosis,
        c.Notes,
        c.CreatedDate AS ConsultationDate
    FROM TblAppointment a
    INNER JOIN TblPatient p ON a.PatientId = p.PatientId
    INNER JOIN TblDoctor d ON a.DoctorId = d.DoctorId
    INNER JOIN TblUser u ON d.UserId = u.UserId
    INNER JOIN TblSpecialization s ON d.SpecializationId = s.SpecializationId
    LEFT JOIN TblConsultation c ON a.AppointmentId = c.AppointmentId
    WHERE a.AppointmentId = @AppointmentId
    AND a.IsActive = 1;
END;
GO

CREATE OR ALTER PROCEDURE sp_GetTodaysAppointmentsByDoctorId
    @DoctorId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        a.AppointmentId,
        a.AppointmentDate,
        a.TokenNumber,
        a.ConsultationStatus,
        p.PatientId,
        p.PatientName,
        p.MobileNumber,
        p.Gender
    FROM TblAppointment a
    INNER JOIN TblPatient p ON a.PatientId = p.PatientId
    WHERE a.DoctorId = @DoctorId
    AND CAST(a.AppointmentDate AS DATE) = CAST(GETDATE() AS DATE)
    AND a.IsActive = 1
    AND p.IsActive = 1
    ORDER BY a.TokenNumber ASC;
END;
GO

DROP PROCEDURE sp_AddPrescribedMedicine

CREATE PROCEDURE sp_AddPrescribedMedicine
    @PatientId INT,
    @DoctorId INT,
    @MedicineName NVARCHAR(100),
    @Dosage NVARCHAR(50),
    @Instructions NVARCHAR(255),
    @PrescribedOn DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @MedicineId INT;
    DECLARE @AppointmentId INT;
    
    -- Get the latest appointment for this patient and doctor
    SELECT TOP 1 @AppointmentId = AppointmentId
    FROM TblAppointment
    WHERE PatientId = @PatientId 
    AND DoctorId = @DoctorId
    AND IsActive = 1
    ORDER BY AppointmentDate DESC;
    
    -- Check if medicine exists, if not insert it
    SELECT @MedicineId = MedicineId 
    FROM TblMedicine 
    WHERE MedicineName = @MedicineName AND IsActive = 1;
    
    IF @MedicineId IS NULL
    BEGIN
        INSERT INTO TblMedicine (MedicineName, IsActive)
        VALUES (@MedicineName, 1);
        SET @MedicineId = SCOPE_IDENTITY();
    END
    
    -- Insert into medicine prescription table
    INSERT INTO TblMedPrescription (MedicineId, Dosage, Duration, AppointmentId, IsActive)
    VALUES (@MedicineId, @Dosage, @Instructions, @AppointmentId, 1);
    
    -- Return success
    SELECT 1 AS Success;
END;
GO


ALTER TABLE TblMedPrescription
ADD PrescribedOn DATETIME NULL DEFAULT GETDATE();
        
    
	USE cmsv2025db;
GO

CREATE PROCEDURE sp_AddPrescribedLabTest
    @PatientId INT,
    @DoctorId INT,
    @LabTestName NVARCHAR(100),
    @Instructions NVARCHAR(255),
    @PrescribedOn DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @LabTestId INT;
    DECLARE @AppointmentId INT;
    
    -- Get the latest appointment for this patient and doctor
    SELECT TOP 1 @AppointmentId = AppointmentId
    FROM TblAppointment
    WHERE PatientId = @PatientId 
    AND DoctorId = @DoctorId
    AND IsActive = 1
    ORDER BY AppointmentDate DESC;
    
    -- Check if lab test exists, if not insert it
    SELECT @LabTestId = LabTestId 
    FROM TblLabTest 
    WHERE TestName = @LabTestName AND IsActive = 1;
    
    IF @LabTestId IS NULL
    BEGIN
        -- First check if category exists, if not create a default category
        DECLARE @DefaultCategoryId INT;
        SELECT @DefaultCategoryId = LabTestCategoryId 
        FROM TblLabTestCategory 
        WHERE LabTestCategoryName = 'General' AND IsActive = 1;
        
        IF @DefaultCategoryId IS NULL
        BEGIN
            INSERT INTO TblLabTestCategory (LabTestCategoryName, IsActive)
            VALUES ('General', 1);
            SET @DefaultCategoryId = SCOPE_IDENTITY();
        END
        
        -- Insert the new lab test
        INSERT INTO TblLabTest (TestName, LabTestCategoryId, IsActive)
        VALUES (@LabTestName, @DefaultCategoryId, 1);
        SET @LabTestId = SCOPE_IDENTITY();
    END
    
    -- Insert into lab prescription table
    INSERT INTO TblLabPrescription (LabTestId, Remarks, AppointmentId, IsActive, CreatedDate)
    VALUES (@LabTestId, @Instructions, @AppointmentId, 1, @PrescribedOn);
    
    -- Return success
    SELECT 1 AS Success;
END;
GO

USE cmsv2025db;
GO

CREATE PROCEDURE sp_GetLabTestReports
    @PatientId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        lpr.LabTestPrescriptionId AS LabTestReportId,
        lpr.LabTestId,
        lt.TestName AS LabTestName,
        lpr.LabTestValue AS Result,
        lpr.CreatedDate AS ReportDate,
        lpr.Remarks AS Instructions,
        p.PatientId,
        p.PatientName,
        d.DoctorId,
        u.FullName AS DoctorName
    FROM TblLabPrescription lpr
    INNER JOIN TblLabTest lt ON lpr.LabTestId = lt.LabTestId
    INNER JOIN TblAppointment a ON lpr.AppointmentId = a.AppointmentId
    INNER JOIN TblPatient p ON a.PatientId = p.PatientId
    INNER JOIN TblDoctor d ON a.DoctorId = d.DoctorId
    INNER JOIN TblUser u ON d.UserId = u.UserId
    WHERE p.PatientId = @PatientId
    AND lpr.IsActive = 1
    AND lt.IsActive = 1
    AND a.IsActive = 1
    AND p.IsActive = 1
    ORDER BY lpr.CreatedDate DESC;
END;
GO

-- Insert some sample lab test data
INSERT INTO TblLabTestCategory (LabTestCategoryName, IsActive) VALUES
('Blood Tests', 1),
('Imaging', 1),
('Urine Tests', 1);

INSERT INTO TblLabTest (TestName, LabTestCategoryId, IsActive) VALUES
('Complete Blood Count', 1, 1),
('Blood Glucose', 1, 1),
('X-Ray Chest', 2, 1),
('Urinalysis', 3, 1);

-- Insert sample lab prescriptions
INSERT INTO TblLabPrescription (LabTestId, LabTestValue, Remarks, AppointmentId, IsActive, CreatedDate) VALUES
(1, 'Normal', 'Fasting required', 1, 1, '2025-09-15'),
(2, '120 mg/dL', 'After meal', 1, 1, '2025-09-15'),
(3, NULL, 'PA view', 2, 1, '2025-09-16'), -- Pending result
(4, 'Clear', 'Morning sample', 3, 1, '2025-09-17');

SELECT * FROM TblUser

-- Add Billing Table
CREATE TABLE TblBilling (
    BillId INT PRIMARY KEY IDENTITY(1,1),
    AppointmentId INT NOT NULL,
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    BillNumber VARCHAR(20) UNIQUE NOT NULL,
    TotalAmount DECIMAL(10,2) NOT NULL,
    ConsultationFee DECIMAL(10,2) NOT NULL,
    MedicineAmount DECIMAL(10,2) DEFAULT 0,
    LabTestAmount DECIMAL(10,2) DEFAULT 0,
    DiscountAmount DECIMAL(10,2) DEFAULT 0,
    TaxAmount DECIMAL(10,2) DEFAULT 0,
    NetAmount DECIMAL(10,2) NOT NULL,
    PaymentStatus VARCHAR(20) DEFAULT 'Pending',
    PaymentMethod VARCHAR(50) NULL,
    BillingDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (AppointmentId) REFERENCES TblAppointment(AppointmentId),
    FOREIGN KEY (PatientId) REFERENCES TblPatient(PatientId),
    FOREIGN KEY (DoctorId) REFERENCES TblDoctor(DoctorId)
);

-- Add Medicine Price Table
CREATE TABLE TblMedicinePrice (
    MedicinePriceId INT PRIMARY KEY IDENTITY(1,1),
    MedicineId INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    EffectiveDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (MedicineId) REFERENCES TblMedicine(MedicineId)
);

SELECT * FROM TblMedicinePrice

-- Add Lab Test Price Table
CREATE TABLE TblLabTestPrice (
    LabTestPriceId INT PRIMARY KEY IDENTITY(1,1),
    LabTestId INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    EffectiveDate DATETIME DEFAULT GETDATE(),
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (LabTestId) REFERENCES TblLabTest(LabTestId)
);

-- Insert sample prices
INSERT INTO TblMedicinePrice (MedicineId, Price) VALUES
(1, 15.00), -- Paracetamol
(2, 120.00), -- Amoxicillin
(3, 25.00), -- Ibuprofen
(4, 10.00); -- Cetirizine

INSERT INTO TblLabTestPrice (LabTestId, Price) VALUES
(1, 300.00), -- Complete Blood Count
(2, 150.00), -- Blood Glucose
(3, 500.00), -- X-Ray Chest
(4, 200.00); -- Urinalysis

-- Create billing stored procedures
CREATE PROCEDURE sp_CreateBill
    @AppointmentId INT,
    @PatientId INT,
    @DoctorId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @BillNumber VARCHAR(20) = 'BIL' + FORMAT(GETDATE(), 'yyyyMMddHHmmss');
    DECLARE @ConsultationFee DECIMAL(10,2);
    DECLARE @MedicineAmount DECIMAL(10,2) = 0;
    DECLARE @LabTestAmount DECIMAL(10,2) = 0;
    DECLARE @DiscountAmount DECIMAL(10,2) = 0;
    DECLARE @TaxAmount DECIMAL(10,2) = 0;
    DECLARE @NetAmount DECIMAL(10,2);
    
    -- Get consultation fee
    SELECT @ConsultationFee = ConsultationFee 
    FROM TblDoctor WHERE DoctorId = @DoctorId;
    
    -- Calculate medicine costs
    SELECT @MedicineAmount = ISNULL(SUM(mp.Price), 0)
    FROM TblMedPrescription mp
    INNER JOIN TblMedicinePrice mpr ON mp.MedicineId = mpr.MedicineId
    WHERE mp.AppointmentId = @AppointmentId AND mp.IsActive = 1;
    
    -- Calculate lab test costs
    SELECT @LabTestAmount = ISNULL(SUM(lp.Price), 0)
    FROM TblLabPrescription lp
    INNER JOIN TblLabTestPrice lpr ON lp.LabTestId = lpr.LabTestId
    WHERE lp.AppointmentId = @AppointmentId AND lp.IsActive = 1;
    
    -- Calculate total and net amount
    DECLARE @TotalAmount DECIMAL(10,2) = @ConsultationFee + @MedicineAmount + @LabTestAmount;
    SET @TaxAmount = @TotalAmount * 0.05; -- 5% tax
    SET @NetAmount = @TotalAmount + @TaxAmount - @DiscountAmount;
    
    -- Insert bill
    INSERT INTO TblBilling (
        AppointmentId, PatientId, DoctorId, BillNumber, 
        TotalAmount, ConsultationFee, MedicineAmount, LabTestAmount,
        DiscountAmount, TaxAmount, NetAmount, PaymentStatus
    )
    VALUES (
        @AppointmentId, @PatientId, @DoctorId, @BillNumber,
        @TotalAmount, @ConsultationFee, @MedicineAmount, @LabTestAmount,
        @DiscountAmount, @TaxAmount, @NetAmount, 'Pending'
    );
    
    SELECT SCOPE_IDENTITY() AS BillId, @BillNumber AS BillNumber, @NetAmount AS NetAmount;
END;
GO

CREATE PROCEDURE sp_GetBillDetails
    @AppointmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        b.BillId, b.BillNumber, b.TotalAmount, b.ConsultationFee, 
        b.MedicineAmount, b.LabTestAmount, b.DiscountAmount, 
        b.TaxAmount, b.NetAmount, b.PaymentStatus, b.PaymentMethod,
        p.PatientName, u.FullName AS DoctorName, s.SpecializationName,
        a.AppointmentDate
    FROM TblBilling b
    INNER JOIN TblAppointment a ON b.AppointmentId = a.AppointmentId
    INNER JOIN TblPatient p ON b.PatientId = p.PatientId
    INNER JOIN TblDoctor d ON b.DoctorId = d.DoctorId
    INNER JOIN TblUser u ON d.UserId = u.UserId
    INNER JOIN TblSpecialization s ON d.SpecializationId = s.SpecializationId
    WHERE b.AppointmentId = @AppointmentId AND b.IsActive = 1;
END;
GO

CREATE PROCEDURE sp_ProcessPayment
    @BillId INT,
    @PaymentMethod VARCHAR(50),
    @AmountPaid DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @NetAmount DECIMAL(10,2);
    SELECT @NetAmount = NetAmount FROM TblBilling WHERE BillId = @BillId;
    
    IF @AmountPaid >= @NetAmount
    BEGIN
        UPDATE TblBilling 
        SET PaymentStatus = 'Paid', 
            PaymentMethod = @PaymentMethod,
            DiscountAmount = ISNULL(DiscountAmount, 0) + (@AmountPaid - @NetAmount)
        WHERE BillId = @BillId;
        
        SELECT 1 AS Success, 'Payment processed successfully' AS Message;
    END
    ELSE
    BEGIN
        SELECT 0 AS Success, 'Amount paid is less than net amount' AS Message;
    END
END;
GO

