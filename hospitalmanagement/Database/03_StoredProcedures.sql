-- ============================================================
-- Hospital Management System - Stored Procedures
-- Run after 01_Schema.sql and 02_Indexes.sql
-- ============================================================

USE HospitalDB;
GO

-- ============================================================
-- PATIENT PROCEDURES
-- ============================================================

-- sp_AddPatient: Register a new patient
CREATE OR ALTER PROCEDURE sp_AddPatient
(
    @PatientCode VARCHAR(20),
    @FullName    VARCHAR(100),
    @DOB         DATE,
    @Gender      VARCHAR(10),
    @Phone       VARCHAR(15),
    @Email       VARCHAR(100) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Patients WHERE PatientCode = @PatientCode)
        THROW 50001, 'Patient code already exists.', 1;

    IF EXISTS (SELECT 1 FROM Patients WHERE Phone = @Phone)
        THROW 50002, 'Phone number already exists.', 1;

    IF @Email IS NOT NULL AND EXISTS (SELECT 1 FROM Patients WHERE Email = @Email)
        THROW 50003, 'Email already exists.', 1;

    INSERT INTO Patients (PatientCode, FullName, DOB, Gender, Phone, Email)
    VALUES (@PatientCode, @FullName, @DOB, @Gender, @Phone, @Email);

    SELECT SCOPE_IDENTITY();
END;
GO

-- sp_GetActivePatients: Get all active patients
CREATE OR ALTER PROCEDURE sp_GetActivePatients
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PatientId,
        PatientCode,
        FullName,
        DOB,
        Gender,
        Phone,
        Email,
        IsActive,
        CreatedDate
    FROM Patients
    WHERE IsActive = 1
    ORDER BY FullName;
END;
GO

-- sp_GetPatientById: Get patient by ID
CREATE OR ALTER PROCEDURE sp_GetPatientById
(
    @PatientId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PatientId,
        PatientCode,
        FullName,
        DOB,
        Gender,
        Phone,
        Email,
        IsActive,
        CreatedDate
    FROM Patients
    WHERE PatientId = @PatientId;
END;
GO

-- sp_UpdatePatient: Update patient details
CREATE OR ALTER PROCEDURE sp_UpdatePatient
(
    @PatientId INT,
    @FullName  VARCHAR(100),
    @DOB       DATE,
    @Gender    VARCHAR(10),
    @Phone     VARCHAR(15),
    @Email     VARCHAR(100) = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Patients WHERE PatientId = @PatientId)
        THROW 50001, 'Patient not found.', 1;

    IF EXISTS (SELECT 1 FROM Patients WHERE Phone = @Phone AND PatientId <> @PatientId)
        THROW 50002, 'Phone number already exists.', 1;

    IF @Email IS NOT NULL AND EXISTS (SELECT 1 FROM Patients WHERE Email = @Email AND PatientId <> @PatientId)
        THROW 50003, 'Email already exists.', 1;

    UPDATE Patients
    SET
        FullName = ISNULL(NULLIF(@FullName, ''), FullName),
        DOB      = ISNULL(@DOB, DOB),
        Gender   = ISNULL(NULLIF(@Gender, ''), Gender),
        Phone    = ISNULL(NULLIF(@Phone, ''), Phone),
        Email    = ISNULL(NULLIF(@Email, ''), Email)
    WHERE PatientId = @PatientId;
END;
GO

-- sp_DeactivatePatient: Soft-delete a patient (sets IsActive = 0)
CREATE OR ALTER PROCEDURE sp_DeactivatePatient
(
    @PatientId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Patients WHERE PatientId = @PatientId)
        THROW 50021, 'Patient not found.', 1;

    UPDATE Patients
    SET IsActive = 0
    WHERE PatientId = @PatientId;
END;
GO

-- ============================================================
-- DOCTOR PROCEDURES
-- ============================================================

-- sp_AddDoctor: Add a new doctor
CREATE OR ALTER PROCEDURE sp_AddDoctor
(
    @DoctorCode      VARCHAR(20),
    @FullName        VARCHAR(100),
    @Specialization  VARCHAR(100),
    @Phone           VARCHAR(15),
    @ConsultationFee DECIMAL(10,2),
    @IsAvailable     BIT = 1
)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Doctors WHERE DoctorCode = @DoctorCode)
        THROW 50001, 'Doctor code already exists.', 1;

    IF EXISTS (SELECT 1 FROM Doctors WHERE Phone = @Phone)
        THROW 50002, 'Phone number already exists.', 1;

    INSERT INTO Doctors (DoctorCode, FullName, Specialization, Phone, ConsultationFee, IsAvailable)
    VALUES (@DoctorCode, @FullName, @Specialization, @Phone, @ConsultationFee, @IsAvailable);

    SELECT SCOPE_IDENTITY();
END;
GO

-- sp_GetAllDoctors: Get all doctors
CREATE OR ALTER PROCEDURE sp_GetAllDoctors
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        DoctorId,
        DoctorCode,
        FullName,
        Specialization,
        Phone,
        ConsultationFee,
        IsAvailable
    FROM Doctors
    ORDER BY FullName;
END;
GO

-- sp_GetDoctorsBySpecialAndAvailability: Get available doctors by specialization
CREATE OR ALTER PROCEDURE sp_GetDoctorsBySpecialAndAvailability
(
    @Specialization VARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        DoctorId,
        DoctorCode,
        FullName,
        Specialization,
        Phone,
        ConsultationFee,
        IsAvailable
    FROM Doctors
    WHERE
        LOWER(Specialization) = LOWER(@Specialization)
        AND IsAvailable = 1
    ORDER BY FullName;
END;
GO

-- ============================================================
-- APPOINTMENT PROCEDURES
-- ============================================================

-- sp_BookAppointment: Book an appointment (with transaction)
CREATE OR ALTER PROCEDURE sp_BookAppointment
(
    @PatientId       INT,
    @DoctorId        INT,
    @AppointmentDate DATETIME
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM Patients WHERE PatientId = @PatientId AND IsActive = 1)
            THROW 50021, 'Patient not found or inactive.', 1;

        IF NOT EXISTS (SELECT 1 FROM Doctors WHERE DoctorId = @DoctorId AND IsAvailable = 1)
            THROW 50022, 'Doctor unavailable.', 1;

        IF @AppointmentDate < GETDATE()
            THROW 50023, 'Appointment date cannot be a past date.', 1;

        IF EXISTS (SELECT 1 FROM Appointments WHERE PatientId = @PatientId AND Status = 'Scheduled')
            THROW 50024, 'Patient already has a scheduled appointment.', 1;

        INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, Status)
        VALUES (@PatientId, @DoctorId, @AppointmentDate, 'Scheduled');

        COMMIT TRANSACTION;

        SELECT SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- sp_CancelAppointment: Cancel a scheduled appointment
CREATE OR ALTER PROCEDURE sp_CancelAppointment
(
    @AppointmentId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Appointments WHERE AppointmentId = @AppointmentId)
        THROW 50025, 'Appointment not found.', 1;

    IF EXISTS (SELECT 1 FROM Appointments WHERE AppointmentId = @AppointmentId AND Status <> 'Scheduled')
        THROW 50026, 'Only scheduled appointments can be cancelled.', 1;

    UPDATE Appointments
    SET
        Status      = 'Cancelled',
        CancelledAt = GETDATE()
    WHERE AppointmentId = @AppointmentId;
END;
GO

-- sp_CompleteAppointment: Mark an appointment as completed
CREATE OR ALTER PROCEDURE sp_CompleteAppointment
(
    @AppointmentId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Appointments WHERE AppointmentId = @AppointmentId)
        THROW 50027, 'Appointment not found.', 1;

    IF EXISTS (SELECT 1 FROM Appointments WHERE AppointmentId = @AppointmentId AND Status <> 'Scheduled')
        THROW 50028, 'Only scheduled appointments can be completed.', 1;

    UPDATE Appointments
    SET Status = 'Completed'
    WHERE AppointmentId = @AppointmentId;
END;
GO

-- sp_GetUpcomingAppointments: All upcoming scheduled appointments
CREATE OR ALTER PROCEDURE sp_GetUpcomingAppointments
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.AppointmentId,
        P.FullName  AS PatientName,
        D.FullName  AS DoctorName,
        D.Specialization,
        A.AppointmentDate,
        A.Status
    FROM Appointments A
    INNER JOIN Patients P ON A.PatientId = P.PatientId
    INNER JOIN Doctors  D ON A.DoctorId  = D.DoctorId
    WHERE
        A.AppointmentDate >= GETDATE()
        AND A.Status = 'Scheduled'
    ORDER BY A.AppointmentDate;
END;
GO

-- sp_GetAppointmentsByDoctor: All appointments for a specific doctor
-- FIX: Added DoctorName and Specialization columns
CREATE OR ALTER PROCEDURE sp_GetAppointmentsByDoctor
(
    @DoctorId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        A.AppointmentId,
        P.FullName  AS PatientName,
        D.FullName  AS DoctorName,
        D.Specialization,
        A.AppointmentDate,
        A.Status
    FROM Appointments A
    INNER JOIN Patients P ON A.PatientId = P.PatientId
    INNER JOIN Doctors  D ON A.DoctorId  = D.DoctorId
    WHERE A.DoctorId = @DoctorId
    ORDER BY A.AppointmentDate;
END;
GO

-- ============================================================
-- REPORT PROCEDURES
-- ============================================================

-- sp_GetAppointmentReport: Consolidated appointment summary
CREATE OR ALTER PROCEDURE sp_GetAppointmentReport
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P.FullName  AS PatientName,
        D.FullName  AS DoctorName,
        D.Specialization,
        A.AppointmentDate,
        A.Status,
        D.ConsultationFee
    FROM Appointments A
    INNER JOIN Patients P ON A.PatientId = P.PatientId
    INNER JOIN Doctors  D ON A.DoctorId  = D.DoctorId
    ORDER BY A.AppointmentDate DESC;
END;
GO

-- sp_GetDoctorAppointmentCounts: Doctors with more than 2 appointments
CREATE OR ALTER PROCEDURE sp_GetDoctorAppointmentCounts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        D.DoctorId,
        D.FullName AS DoctorName,
        COUNT(A.AppointmentId) AS TotalAppointments
    FROM Doctors D
    INNER JOIN Appointments A ON D.DoctorId = A.DoctorId
    GROUP BY D.DoctorId, D.FullName
    HAVING COUNT(A.AppointmentId) > 2;
END;
GO

-- sp_GetRevenueBySpecialization: Total revenue grouped by specialization
CREATE OR ALTER PROCEDURE sp_GetRevenueBySpecialization
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        D.Specialization,
        SUM(D.ConsultationFee) AS TotalRevenue
    FROM Doctors D
    INNER JOIN Appointments A ON D.DoctorId = A.DoctorId
    WHERE A.Status = 'Completed'
    GROUP BY D.Specialization;
END;
GO

-- sp_GetDuplicateBookings: Patients booked with same doctor on same date
CREATE OR ALTER PROCEDURE sp_GetDuplicateBookings
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P.FullName              AS PatientName,
        D.FullName              AS DoctorName,
        CAST(A.AppointmentDate AS DATE) AS AppointmentDate
    FROM Appointments A
    INNER JOIN Patients P ON A.PatientId = P.PatientId
    INNER JOIN Doctors  D ON A.DoctorId  = D.DoctorId
    GROUP BY
        P.FullName,
        D.FullName,
        CAST(A.AppointmentDate AS DATE)
    HAVING COUNT(*) > 1;
END;
GO

-- sp_GetAppointmentsNext7Days: Appointments in the next 7 days
CREATE OR ALTER PROCEDURE sp_GetAppointmentsNext7Days
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        P.FullName  AS PatientName,
        D.FullName  AS DoctorName,
        D.Specialization,
        A.AppointmentDate,
        A.Status,
        D.ConsultationFee
    FROM Appointments A
    INNER JOIN Patients P ON A.PatientId = P.PatientId
    INNER JOIN Doctors  D ON A.DoctorId  = D.DoctorId
    WHERE
        A.AppointmentDate BETWEEN GETDATE() AND DATEADD(DAY, 7, GETDATE())
    ORDER BY A.AppointmentDate;
END;
GO
