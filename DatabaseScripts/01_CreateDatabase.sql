-- Sistema de Control de Asistencia - Script de Creación de Base de Datos
-- MySQL 8.0+

-- Crear base de datos
CREATE DATABASE IF NOT EXISTS AttendanceDB
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE AttendanceDB;

-- Tabla: Departments
CREATE TABLE IF NOT EXISTS Departments (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Description VARCHAR(500),
    ManagerId INT,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_name (Name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabla: Employees
CREATE TABLE IF NOT EXISTS Employees (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    EmployeeId VARCHAR(50) NOT NULL UNIQUE,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    DepartmentId INT,
    Position VARCHAR(100),
    Email VARCHAR(100),
    Phone VARCHAR(20),
    HireDate DATE,
    PhotoPath VARCHAR(500),
    Status INT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME,
    FOREIGN KEY (DepartmentId) REFERENCES Departments(Id) ON DELETE SET NULL,
    INDEX idx_employee_id (EmployeeId),
    INDEX idx_email (Email),
    INDEX idx_status (Status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabla: Devices
CREATE TABLE IF NOT EXISTS Devices (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    SerialNumber VARCHAR(100),
    IpAddress VARCHAR(50) NOT NULL,
    Port INT NOT NULL DEFAULT 4370,
    Location VARCHAR(200),
    DeviceModel VARCHAR(50),
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    LastSync DATETIME,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_ip_address (IpAddress),
    INDEX idx_serial_number (SerialNumber)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabla: AttendanceRecords
CREATE TABLE IF NOT EXISTS AttendanceRecords (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    EmployeeId INT NOT NULL,
    DeviceId INT,
    CheckTime DATETIME NOT NULL,
    CheckType INT NOT NULL DEFAULT 0,
    VerifyMode INT NOT NULL DEFAULT 1,
    WorkCode INT,
    Status INT NOT NULL DEFAULT 1,
    Temperature DECIMAL(5,2),
    TicketPrinted BOOLEAN NOT NULL DEFAULT FALSE,
    TicketPrintTime DATETIME,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE,
    FOREIGN KEY (DeviceId) REFERENCES Devices(Id) ON DELETE SET NULL,
    INDEX idx_check_time (CheckTime),
    INDEX idx_employee_check (EmployeeId, CheckTime),
    INDEX idx_device (DeviceId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabla: Schedules
CREATE TABLE IF NOT EXISTS Schedules (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    EmployeeId INT NOT NULL,
    DayOfWeek INT NOT NULL,
    CheckInTime TIME NOT NULL,
    CheckOutTime TIME NOT NULL,
    GracePeriodMinutes INT NOT NULL DEFAULT 15,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE,
    INDEX idx_employee_day (EmployeeId, DayOfWeek)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabla: Printers
CREATE TABLE IF NOT EXISTS Printers (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    PrinterName VARCHAR(200) NOT NULL,
    DeviceId INT,
    IpAddress VARCHAR(50),
    ConnectionType INT NOT NULL DEFAULT 1,
    PaperWidth INT NOT NULL DEFAULT 80,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    LastPrint DATETIME,
    FOREIGN KEY (DeviceId) REFERENCES Devices(Id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabla: TicketTemplates
CREATE TABLE IF NOT EXISTS TicketTemplates (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    HeaderText VARCHAR(200),
    FooterText VARCHAR(200),
    IncludeLogo BOOLEAN NOT NULL DEFAULT FALSE,
    LogoPath VARCHAR(500),
    IncludePhoto BOOLEAN NOT NULL DEFAULT FALSE,
    FontSize INT NOT NULL DEFAULT 10,
    IsDefault BOOLEAN NOT NULL DEFAULT FALSE,
    INDEX idx_is_default (IsDefault)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabla: AttendanceLogs
CREATE TABLE IF NOT EXISTS AttendanceLogs (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ActionType VARCHAR(100) NOT NULL,
    Description VARCHAR(500),
    EmployeeId INT,
    DeviceId INT,
    IpAddress VARCHAR(50),
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_created_at (CreatedAt),
    INDEX idx_action_type (ActionType)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Tabla: Users
CREATE TABLE IF NOT EXISTS Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(500) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    Role INT NOT NULL DEFAULT 3,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    LastLogin DATETIME,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_username (Username),
    INDEX idx_email (Email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
