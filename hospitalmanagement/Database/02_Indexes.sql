-- ============================================================
-- Hospital Management System - Indexes
-- Run after 01_Schema.sql
-- ============================================================

USE HospitalDB;
GO

-- Index on DoctorId for appointment lookups by doctor
CREATE INDEX IX_Appointments_DoctorId
ON Appointments(DoctorId);
GO

-- Index on AppointmentDate for date-based filtering
CREATE INDEX IX_Appointments_Date
ON Appointments(AppointmentDate);
GO

-- Composite index for querying by doctor and date together
CREATE INDEX IX_Appointments_Doctor_Date
ON Appointments(DoctorId, AppointmentDate);
GO

-- Filtered unique index on Email (NULL emails are allowed and not unique-checked)
CREATE UNIQUE INDEX UQ_Patients_Email
ON Patients(Email)
WHERE Email IS NOT NULL;
GO
