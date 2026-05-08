USE DormitoryDB;
GO

-- 1. Удаляем старую таблицу Payments
IF EXISTS (SELECT * FROM sys.objects WHERE name = 'Payments' AND type = 'U')
BEGIN
    DROP TABLE Payments;
END
GO

-- 2. Создаём таблицу заново
CREATE TABLE Payments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL
);
GO

-- 3. Добавляем внешний ключ
ALTER TABLE Payments ADD CONSTRAINT FK_Payments_Student 
FOREIGN KEY (StudentId) REFERENCES Students(Id);
GO

-- 4. Добавляем платежи (с просрочками!)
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

-- 5. ПРОВЕРКА: список должников
SELECT 
    s.FullName AS 'ФИО',
    s.StudentCard AS 'Студенческий билет',
    p.Amount AS 'Сумма долга',
    DATEDIFF(DAY, p.PaymentDate, GETDATE()) AS 'Дней просрочки'
FROM Students s
INNER JOIN Payments p ON s.Id = p.StudentId
WHERE p.Status = 'просрочка';
GO