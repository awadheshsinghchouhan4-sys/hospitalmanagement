-- ============================================================
-- Hospital Management System - Sample Data
-- Run after 03_StoredProcedures.sql
-- ============================================================

USE HospitalDB;
GO

-- ============================================================
-- PATIENTS
-- ============================================================
EXEC sp_AddPatient 'PT001', 'Rahul Sharma',  '1998-05-12', 'male',   '9876500001', 'rahul@gmail.com';
EXEC sp_AddPatient 'PT002', 'Priya Singh',   '1995-08-20', 'female', '9876500002', 'priya@gmail.com';
EXEC sp_AddPatient 'PT003', 'Amit Kumar',    '2000-01-15', 'male',   '9876500003', 'amit@gmail.com';
EXEC sp_AddPatient 'PT004', 'Sneha Reddy',   '1997-11-25', 'female', '9876500004', 'sneha@gmail.com';
EXEC sp_AddPatient 'PT005', 'Karan Patel',   '1993-03-18', 'male',   '9876500005', 'karan@gmail.com';
GO

-- ============================================================
-- DOCTORS
-- ============================================================
EXEC sp_AddDoctor 'DR001', 'Dr. Rajesh Verma',  'Cardiology',   '9998800001', 5000.00, 1;
EXEC sp_AddDoctor 'DR002', 'Dr. Meena Kapoor',  'Neurology',    '9998800002', 7000.00, 1;
EXEC sp_AddDoctor 'DR003', 'Dr. Arjun Rao',     'Orthopedics',  '9998800003', 6000.00, 1;
EXEC sp_AddDoctor 'DR004', 'Dr. Pooja Sharma',  'Dermatology',  '9998800004', 4000.00, 0;
EXEC sp_AddDoctor 'DR005', 'Dr. Vikram Singh',  'Cardiology',   '9998800005', 5500.00, 1;
GO

-- ============================================================
-- APPOINTMENTS (direct inserts for sample/test data)
-- ============================================================
INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate, Status)
VALUES
(1, 100, DATEADD(DAY, 1, GETDATE()), 'Scheduled'),
(2, 100, DATEADD(DAY, 2, GETDATE()), 'Completed'),
(3, 101, DATEADD(DAY, 3, GETDATE()), 'Scheduled'),
(4, 102, DATEADD(DAY, 4, GETDATE()), 'Completed'),
(5, 104, DATEADD(DAY, 5, GETDATE()), 'Cancelled');
GO

-- Update CancelledAt for cancelled appointment
UPDATE Appointments
SET CancelledAt = GETDATE()
WHERE Status = 'Cancelled';
GO
