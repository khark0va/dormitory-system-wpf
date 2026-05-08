USE master;
GO

-- 1. Удаляем базу (если есть)
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'DormitoryDB')
BEGIN
    ALTER DATABASE DormitoryDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE DormitoryDB;
END
GO

-- 2. Создаём базу заново с русской кодировкой
CREATE DATABASE DormitoryDB COLLATE Cyrillic_General_CI_AS;
GO

USE DormitoryDB;
GO

-- 3. Таблица пользователей
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Login NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Komendant', 'Buhgalter', 'Student'))
);
GO

-- 4. Таблица студентов
CREATE TABLE Students (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    StudentCard NVARCHAR(20) UNIQUE NOT NULL,
    Phone NVARCHAR(20),
    UserId INT FOREIGN KEY REFERENCES Users(Id)
);
GO

-- 5. Таблица комнат
CREATE TABLE Rooms (
    Id INT PRIMARY KEY IDENTITY(1,1),
    RoomNumber NVARCHAR(10) UNIQUE NOT NULL,
    MaxStudents INT DEFAULT 4
);
GO

-- 6. Таблица заселений
CREATE TABLE CheckIns (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT FOREIGN KEY REFERENCES Students(Id),
    RoomId INT FOREIGN KEY REFERENCES Rooms(Id),
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NULL
);
GO

-- 7. Таблица платежей
CREATE TABLE Payments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT FOREIGN KEY REFERENCES Students(Id),
    Amount DECIMAL(10,2) NOT NULL,
    PaymentDate DATE NOT NULL,
    Status NVARCHAR(20) DEFAULT 'ожидание'
);
GO

-- 8. Таблица нарушений
CREATE TABLE Violations (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT FOREIGN KEY REFERENCES Students(Id),
    ViolationDate DATE NOT NULL,
    Description NVARCHAR(255),
    FineAmount DECIMAL(10,2) DEFAULT 0
);
GO

-- 9. ТЕСТОВЫЕ ДАННЫЕ
INSERT INTO Users (Login, Password, Role) VALUES 
('komendant', '123', 'Komendant'),
('buhgalter', '123', 'Buhgalter'),
('student1', '123', 'Student'),
('student2', '123', 'Student');
GO

INSERT INTO Rooms (RoomNumber, MaxStudents) VALUES 
('101', 4), ('102', 4), ('103', 3), ('104', 4), ('201', 4), ('202', 3);
GO

INSERT INTO Students (FullName, StudentCard, Phone, UserId) VALUES 
('Екатерина Туркина', 'ST001', '+79123456789', 3),
('Мария Петрова', 'ST002', '+79234567890', 4),
('Алексей Сидоров', 'ST003', '+79345678901', NULL),
('Дмитрий Иванов', 'ST004', '+79456789012', NULL),
('Анна Смирнова', 'ST005', '+79567890123', NULL),
('Ольга Кузнецова', 'ST006', '+79678901234', NULL);
GO

-- 10. Добавляем платежи с просрочками
INSERT INTO Payments (StudentId, Amount, PaymentDate, Status) VALUES
(1, 5200, '2025-02-10', 'просрочка'),
(3, 5200, '2025-01-20', 'просрочка'),
(6, 5500, '2025-01-25', 'просрочка'),
(1, 4800, '2024-09-10', 'оплачено'),
(1, 4800, '2024-10-10', 'оплачено'),
(1, 4800, '2024-11-10', 'оплачено'),
(1, 4800, '2024-12-10', 'оплачено'),
(1, 4800, '2025-01-10', 'оплачено'),
(2, 4800, '2024-09-15', 'оплачено'),
(2, 4800, '2024-10-15', 'оплачено'),
(2, 4800, '2024-11-15', 'оплачено'),
(2, 4800, '2024-12-15', 'оплачено'),
(2, 4800, '2025-01-15', 'оплачено'),
(2, 5200, '2025-02-15', 'ожидание'),
(3, 4800, '2024-09-20', 'оплачено'),
(3, 4800, '2024-10-20', 'оплачено'),
(3, 4800, '2024-11-20', 'оплачено'),
(3, 4800, '2024-12-20', 'оплачено'),
(4, 5200, '2024-10-10', 'оплачено'),
(4, 5200, '2024-11-10', 'оплачено'),
(4, 5200, '2024-12-10', 'оплачено'),
(4, 5500, '2025-01-10', 'ожидание'),
(5, 5500, '2025-01-15', 'оплачено'),
(5, 5500, '2025-02-15', 'ожидание');
GO

-- 11. Заселения
INSERT INTO CheckIns (StudentId, RoomId, CheckInDate, CheckOutDate) VALUES
(1, 1, '2024-09-01', NULL),
(2, 2, '2024-09-01', NULL),
(4, 1, '2024-10-01', NULL),
(5, 4, '2025-01-10', NULL);
GO

-- 12. Нарушения
INSERT INTO Violations (StudentId, ViolationDate, Description, FineAmount) VALUES
(1, '2024-10-25', 'Шум после 23:00', 500),
(1, '2024-11-10', 'Курение в комнате', 1000),
(1, '2025-01-15', 'Порча имущества', 2000),
(2, '2024-12-05', 'Просрочка оплаты', 200),
(4, '2025-01-10', 'Неуважение к соседям', 300),
(4, '2025-01-25', 'Алкоголь в общежитии', 1500);
GO

-- 13. ПРОВЕРКА: список должников
SELECT 
    s.FullName AS 'ФИО',
    s.StudentCard AS 'Студенческий билет',
    p.Amount AS 'Сумма долга',
    DATEDIFF(DAY, p.PaymentDate, GETDATE()) AS 'Дней просрочки'
FROM Students s
INNER JOIN Payments p ON s.Id = p.StudentId
WHERE p.Status = 'просрочка';
GO

-- 14. Посмотрим все платежи
SELECT * FROM Payments;
GO