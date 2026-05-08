USE DormitoryDB;
GO

-- Посмотрим текущие статусы
SELECT Id, StudentId, Amount, Status, PaymentDate FROM Payments;
GO

-- Обновим статусы на "просрочка" для тех, у кого есть долги
-- Екатерина Туркина (StudentId=1) - должна за февраль
UPDATE Payments SET Status = 'просрочка' WHERE StudentId = 1 AND PaymentDate >= '2025-02-01';

-- Алексей Сидоров (StudentId=3) - должен за январь
UPDATE Payments SET Status = 'просрочка' WHERE StudentId = 3 AND PaymentDate >= '2025-01-01';

-- Ольга Кузнецова (StudentId=6) - должна с первого месяца
UPDATE Payments SET Status = 'просрочка' WHERE StudentId = 6;

-- Добавим ещё должников для наглядности
-- Дмитрий Иванов (StudentId=4)
UPDATE Payments SET Status = 'просрочка' WHERE StudentId = 4 AND PaymentDate >= '2025-01-01';

-- Посмотрим результат
SELECT s.FullName, p.Amount, p.Status, p.PaymentDate 
FROM Payments p
JOIN Students s ON p.StudentId = s.Id
WHERE p.Status = 'просрочка'
ORDER BY s.FullName;
GO