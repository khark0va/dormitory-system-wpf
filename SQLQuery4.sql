USE DormitoryDB;
GO

-- Удаляем старую таблицу
DROP TABLE IF EXISTS Payments;
GO

-- Создаём заново с UNICODE (N перед строками обязателен)
CREATE TABLE Payments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentDate DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT N'ожидание'
);
GO

ALTER TABLE Payments ADD CONSTRAINT FK_Payments_Student 
FOREIGN KEY (StudentId) REFERENCES Students(Id);
GO

-- Вставляем данные с N перед строкой (UNICODE)
INSERT INTO Payments (StudentId, Amount, PaymentDate, Status) VALUES
(1, 5200, '2025-02-10', N'просрочка'),
(3, 5200, '2025-01-20', N'просрочка'),
(6, 5500, '2025-01-25', N'просрочка'),
(1, 4800, '2024-09-10', N'оплачено'),
(2, 4800, '2025-02-15', N'ожидание');
GO

-- Проверяем
SELECT Status FROM Payments;
GO