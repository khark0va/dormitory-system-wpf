USE DormitoryDB;
GO

-- Посмотрим текущие статусы
SELECT Id, StudentId, Amount, Status, PaymentDate FROM Payments;
GO

-- Обновим статусы на правильные русские
UPDATE Payments SET Status = 'просрочка' WHERE Status LIKE '%просроч%' OR Status LIKE '%?????%';
UPDATE Payments SET Status = 'оплачено' WHERE Status LIKE '%оплач%' OR Status LIKE '%??????%';
UPDATE Payments SET Status = 'ожидание' WHERE Status LIKE '%ожид%' OR Status LIKE '%??????%';

-- Если не обновилось - установим явно
UPDATE Payments SET Status = 'просрочка' WHERE StudentId IN (1, 3, 6);
UPDATE Payments SET Status = 'оплачено' WHERE StudentId = 2;
UPDATE Payments SET Status = 'ожидание' WHERE StudentId = 4;

-- Проверим результат
SELECT Id, StudentId, Status FROM Payments;
GO