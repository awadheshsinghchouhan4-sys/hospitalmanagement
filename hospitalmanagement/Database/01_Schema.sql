-- ============================================================
-- Hospital Management System - Schema Creation
-- Run this script first
-- ============================================================

CREATE DATABASE HospitalDB;
GO

USE HospitalDB;
GO

-- ============================================================
-- TABLE: Patients
-- ============================================================
CREATE TABLE Patients
(
    PatientId   INT PRIMARY KEY IDENTITY(1,1),
    PatientCode VARCHAR(20)  UNIQUE NOT NULL,
    FullName    VARCHAR(100) NOT NULL,
    DOB         DATE         NOT NULL CHECK (DOB <= GETDATE()),
    Gender      VARCHAR(10)  NOT NULL CHECK (Gender IN ('male','female','other')),
    Phone       VARCHAR(15)  UNIQUE NOT NULL,
    Email       VARCHAR(100) UNIQUE NULL,
    IsActive    BIT          DEFAULT 1 NOT NULL,
    CreatedDate DATETIME     DEFAULT GETDATE()
);
GO

-- ============================================================
-- TABLE: Doctors
-- ============================================================
CREATE TABLE Doctors
(
    DoctorId        INT PRIMARY KEY IDENTITY(100,1),
    DoctorCode      VARCHAR(20)   UNIQUE NOT NULL,
    FullName        VARCHAR(100)  NOT NULL,
    Specialization  VARCHAR(100)  NOT NULL,
    Phone           VARCHAR(15)   UNIQUE NOT NULL,
    ConsultationFee DECIMAL(10,2) NOT NULL CHECK (ConsultationFee > 0),
    IsAvailable     BIT           DEFAULT 1 NOT NULL
);
GO

-- ============================================================
-- TABLE: Appointments
-- ============================================================
CREATE TABLE Appointments
(
    AppointmentId   INT PRIMARY KEY IDENTITY(1,1),
    PatientId       INT          NOT NULL,
    DoctorId        INT          NOT NULL,
    AppointmentDate DATETIME     NOT NULL,
    Status          VARCHAR(20)  NOT NULL CHECK (Status IN ('Scheduled','Completed','Cancelled')),
    CancelledAt     DATETIME     NULL,
    CreatedDate     DATETIME     DEFAULT GETDATE(),

    FOREIGN KEY (PatientId) REFERENCES Patients(PatientId),
    FOREIGN KEY (DoctorId)  REFERENCES Doctors(DoctorId)
);
GO
