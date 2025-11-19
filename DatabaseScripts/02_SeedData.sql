-- Script de Datos de Ejemplo para el Sistema de Asistencia

USE AttendanceDB;

-- Usuario administrador por defecto
-- Usuario: admin
-- Contraseña: admin123
INSERT INTO Users (Username, PasswordHash, FullName, Email, Role, IsActive, CreatedAt)
VALUES (
    'admin',
    '$2a$11$YourBCryptHashHere', -- Esto será generado por la aplicación
    'Administrador del Sistema',
    'admin@empresa.com',
    1, -- Admin
    TRUE,
    NOW()
) ON DUPLICATE KEY UPDATE Username = Username;

-- Departamento por defecto
INSERT INTO Departments (Name, Description, CreatedAt)
VALUES ('General', 'Departamento General', NOW())
ON DUPLICATE KEY UPDATE Name = Name;

-- Template de ticket minimalista por defecto
INSERT INTO TicketTemplates (Name, HeaderText, FooterText, IncludeLogo, IncludePhoto, FontSize, IsDefault)
VALUES ('Minimalista', '', '', FALSE, FALSE, 10, TRUE)
ON DUPLICATE KEY UPDATE Name = Name;

-- Datos de ejemplo para pruebas (opcional)

-- Más departamentos
INSERT INTO Departments (Name, Description, CreatedAt) VALUES
('Recursos Humanos', 'Departamento de Recursos Humanos', NOW()),
('Tecnología', 'Departamento de TI', NOW()),
('Ventas', 'Departamento de Ventas', NOW()),
('Operaciones', 'Departamento de Operaciones', NOW());

-- Empleados de ejemplo
INSERT INTO Employees (EmployeeId, FirstName, LastName, DepartmentId, Position, Email, Phone, HireDate, Status, CreatedAt) VALUES
('001', 'Juan', 'Pérez', 1, 'Gerente General', 'juan.perez@empresa.com', '5551234567', '2023-01-15', 1, NOW()),
('002', 'María', 'García', 2, 'Coordinadora de RRHH', 'maria.garcia@empresa.com', '5551234568', '2023-02-01', 1, NOW()),
('003', 'Carlos', 'López', 3, 'Desarrollador Senior', 'carlos.lopez@empresa.com', '5551234569', '2023-03-10', 1, NOW()),
('004', 'Ana', 'Martínez', 4, 'Ejecutiva de Ventas', 'ana.martinez@empresa.com', '5551234570', '2023-04-05', 1, NOW()),
('005', 'Pedro', 'Rodríguez', 5, 'Supervisor de Operaciones', 'pedro.rodriguez@empresa.com', '5551234571', '2023-05-20', 1, NOW());

-- Horarios de ejemplo (Lunes a Viernes, 9:00 AM - 6:00 PM)
INSERT INTO Schedules (EmployeeId, DayOfWeek, CheckInTime, CheckOutTime, GracePeriodMinutes, IsActive) VALUES
-- Empleado 1 (Juan Pérez)
(1, 1, '09:00:00', '18:00:00', 15, TRUE), -- Lunes
(1, 2, '09:00:00', '18:00:00', 15, TRUE), -- Martes
(1, 3, '09:00:00', '18:00:00', 15, TRUE), -- Miércoles
(1, 4, '09:00:00', '18:00:00', 15, TRUE), -- Jueves
(1, 5, '09:00:00', '18:00:00', 15, TRUE), -- Viernes

-- Empleado 2 (María García)
(2, 1, '09:00:00', '18:00:00', 15, TRUE),
(2, 2, '09:00:00', '18:00:00', 15, TRUE),
(2, 3, '09:00:00', '18:00:00', 15, TRUE),
(2, 4, '09:00:00', '18:00:00', 15, TRUE),
(2, 5, '09:00:00', '18:00:00', 15, TRUE);

-- Dispositivo de ejemplo
INSERT INTO Devices (Name, SerialNumber, IpAddress, Port, Location, DeviceModel, IsActive, CreatedAt) VALUES
('ZKTeco Principal', 'ZK123456', '192.168.1.100', 4370, 'Recepción Principal', 'ZKTeco K40', TRUE, NOW());

-- Impresora de ejemplo
INSERT INTO Printers (Name, PrinterName, DeviceId, ConnectionType, PaperWidth, IsActive) VALUES
('Impresora Recepción', 'GTP801', 1, 1, 80, TRUE);

COMMIT;
