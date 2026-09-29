-- =============================================
-- DATABASE CHO PHAN MEM QUAN LY PHONG KHAM MAT
-- TOI THIEU: 2 BANG (BENH NHAN & HO SO KHAM)
-- =============================================

CREATE DATABASE HospitalEyeCareDB;
GO

USE HospitalEyeCareDB;
GO

-- 1. BANG BENH NHAN
CREATE TABLE Patients (
    PatientID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    DateOfBirth DATE,
    Gender NVARCHAR(10),
    Phone VARCHAR(15),
    Address NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- 2. BANG HO SO KHAM & KET QUA AI
CREATE TABLE Examinations (
    ExamID INT IDENTITY(1,1) PRIMARY KEY,
    PatientID INT NOT NULL,
    ExamDate DATETIME DEFAULT GETDATE(),
    ImagePath NVARCHAR(500),
    Diagnosis NVARCHAR(100),
    Confidence FLOAT,
    DoctorNotes NVARCHAR(500),
    CONSTRAINT FK_Examinations_Patients FOREIGN KEY (PatientID) REFERENCES Patients(PatientID) ON DELETE CASCADE
);
GO

-- DU LIEU MAU DE TEST
INSERT INTO Patients (FullName, DateOfBirth, Gender, Phone, Address)
VALUES 
(N'Nguyễn Văn An', '1980-05-15', N'Nam', '0901234567', N'Hà Nội'),
(N'Trần Thị Mai', '1975-10-20', N'Nữ', '0912345678', N'TP. Hồ Chí Minh');
GO
