USE DormitoryDB;
GO

-- Посмотрим текущие статусы
SELECT Id, StudentId, Amount, Status FROM Payments;
GO

-- Добавим просрочки для нескольких студентов
UPDATE Payments SET Status = 'просрочка' WHERE StudentId = 1 AND Status != 'оплачено';
UPDATE Payments SET Status = 'просрочка' WHERE StudentId = 3;
UPDATE Payments SET Status = 'просрочка' WHERE StudentId = 6;

-- Если нет записей - создадим новые с просрочкой
INSERT INTO Payments (StudentId, Amount, PaymentDate, Status) VALUES
(1, 5200, '2025-02-10', 'просрочка'),
(3, 5200, '2025-01-20', 'просрочка'),
(6, 5500, '2025-01-25', 'просрочка');
GO

-- Проверим список должников
SELECT 
    s.FullName AS 'ФИО',
    s.StudentCard AS 'Студенческий билет',
    p.Amount AS 'Сумма долга',
    DATEDIFF(DAY, p.PaymentDate, GETDATE()) AS 'Дней просрочки'
FROM Students s
JOIN Payments p ON s.Id = p.StudentId
WHERE p.Status = 'просрочка';
GO