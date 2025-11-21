
CREATE TABLE EducationalInstitutions (
    InstitutionID INT IDENTITY(1,1) PRIMARY KEY,
    InstitutionName NVARCHAR(150) NOT NULL UNIQUE
);


CREATE TABLE Nominations (
    NominationID INT IDENTITY(1,1) PRIMARY KEY,
    NominationName NVARCHAR(100) NOT NULL UNIQUE
);


go
CREATE FUNCTION dbo.HashPassword(@Password NVARCHAR(100))
RETURNS VARBINARY(64)
AS
BEGIN
    RETURN HASHBYTES('SHA2_256', @Password);
END;
GO


CREATE TABLE Participants (
    ParticipantID INT IDENTITY(1,1) PRIMARY KEY,
    LastName NVARCHAR(50) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50) NULL,
    InstitutionID INT NOT NULL,
    Supervisor NVARCHAR(100) NOT NULL,
    NominationID INT NOT NULL,
    Phone NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARBINARY(64) NOT NULL,


    CONSTRAINT FK_Participants_Institution 
        FOREIGN KEY (InstitutionID) 
        REFERENCES EducationalInstitutions(InstitutionID)
        ON DELETE CASCADE,

    CONSTRAINT FK_Participants_Nomination 
        FOREIGN KEY (NominationID) 
        REFERENCES Nominations(NominationID)
        ON DELETE CASCADE
);
GO



-- 5.1. Образовательные учреждения (6+)
INSERT INTO EducationalInstitutions (InstitutionName) VALUES
('МБОУ СОШ №1 г. Москва'),
('ГБОУ Лицей №2 г. Санкт-Петербург'),
('МАОУ Гимназия №5 г. Новосибирск'),
('МБОУ СОШ №15 г. Екатеринбург'),
('ГБОУ Школа №21 г. Казань'),
('МБОУ СОШ №7 г. Воронеж');

-- 5.2. Номинации (3)
INSERT INTO Nominations (NominationName) VALUES
('Математика'),
('Информатика'),
('Физика');

-- 5.3. Участники (15)
INSERT INTO Participants (LastName, FirstName, MiddleName, InstitutionID, Supervisor, NominationID, Phone, Email, Login, PasswordHash) VALUES
('Иванов', 'Иван', 'Иванович', 1, 'Петров А.В.', 1, '+79991112233', 'ivanov@mail.ru', 'ivanov_ii', dbo.HashPassword('pass123')),
('Петрова', 'Анна', 'Сергеевна', 1, 'Петров А.В.', 1, '+79991112234', 'petrova@mail.ru', 'petrova_as', dbo.HashPassword('anna2025')),
('Сидоров', 'Дмитрий', 'Алексеевич', 2, 'Иванова Е.П.', 2, '+79991112235', 'sidorov@mail.ru', 'sidorov_da', dbo.HashPassword('dm123')),
('Козлов', 'Михаил', 'Петрович', 2, 'Иванова Е.П.', 2, '+79991112236', 'kozlov@mail.ru', 'kozlov_mp', dbo.HashPassword('kozlov_pass')),
('Новикова', 'Елена', 'Викторовна', 3, 'Смирнов К.Л.', 1, '+79991112237', 'novikova@mail.ru', 'novikova_ev', dbo.HashPassword('elena_n')),
('Смирнов', 'Алексей', 'Дмитриевич', 3, 'Смирнов К.Л.', 1, '+79991112238', 'smirnov@mail.ru', 'smirnov_ad', dbo.HashPassword('alex2025')),
('Федоров', 'Сергей', 'Игоревич', 4, 'Кузнецова О.Н.', 3, '+79991112239', 'fedorov@mail.ru', 'fedorov_si', dbo.HashPassword('serg_fed')),
('Морозова', 'Ольга', 'Александровна', 4, 'Кузнецова О.Н.', 3, '+79991112240', 'morozova@mail.ru', 'morozova_oa', dbo.HashPassword('olga2025')),
('Волков', 'Павел', 'Николаевич', 5, 'Лебедев В.С.', 2, '+79991112241', 'volkov@mail.ru', 'volkov_pn', dbo.HashPassword('pavel_v')),
('Лебедева', 'Мария', 'Андреевна', 5, 'Лебедев В.С.', 2, '+79991112242', 'lebedeva@mail.ru', 'lebedeva_ma', dbo.HashPassword('maria_l')),
('Орлов', 'Андрей', 'Владимирович', 6, 'Соколов Д.А.', 1, '+79991112243', 'orlov@mail.ru', 'orlov_av', dbo.HashPassword('andrey_o')),
('Соколова', 'Дарья', 'Михайловна', 6, 'Соколов Д.А.', 1, '+79991112244', 'sokolova@mail.ru', 'sokolova_dm', dbo.HashPassword('darya_s')),
('Кузнецов', 'Никита', 'Александрович', 1, 'Петров А.В.', 2, '+79991112245', 'kuznetsov@mail.ru', 'kuznetsov_na', dbo.HashPassword('nikita_k')),
('Попова', 'Виктория', 'Данииловна', 2, 'Иванова Е.П.', 3, '+79991112246', 'popova@mail.ru', 'popova_vd', dbo.HashPassword('vika_p')),
('Васильев', 'Артем', 'Романович', 3, 'Смирнов К.Л.', 1, '+79991112247', 'vasilyev@mail.ru', 'vasilyev_ar', dbo.HashPassword('artem_v'));
GO



-- 6.1. Участники по номинациям
CREATE VIEW vw_ParticipantsByNomination AS
SELECT 
    n.NominationName,
    COUNT(p.ParticipantID) AS ParticipantCount
FROM Nominations n
LEFT JOIN Participants p ON n.NominationID = p.NominationID
GROUP BY n.NominationName;
GO

-- 6.2. Участники по учреждениям
CREATE VIEW vw_ParticipantsByInstitution AS
SELECT 
    ei.InstitutionName,
    COUNT(p.ParticipantID) AS ParticipantCount
FROM EducationalInstitutions ei
LEFT JOIN Participants p ON ei.InstitutionID = p.InstitutionID
GROUP BY ei.InstitutionName;
GO

-- 6.3. Руководители
CREATE VIEW vw_Supervisors AS
SELECT 
    Supervisor,
    COUNT(ParticipantID) AS ParticipantCount
FROM Participants
GROUP BY Supervisor;
GO

-- 6.4. Номинации с < 3 участниками
CREATE VIEW vw_NominationsLessThan3 AS
SELECT 
    n.NominationName,
    COUNT(p.ParticipantID) AS ParticipantCount
FROM Nominations n
LEFT JOIN Participants p ON n.NominationID = p.NominationID
GROUP BY n.NominationName
HAVING COUNT(p.ParticipantID) < 3;
GO

-- =============================================
-- ПРОВЕРКА
-- =============================================
SELECT 'Учреждения:', COUNT(*) FROM EducationalInstitutions;
SELECT 'Номинации:', COUNT(*) FROM Nominations;
SELECT 'Участники:', COUNT(*) FROM Participants;

-- Примеры отчётов
SELECT * FROM vw_ParticipantsByNomination;
SELECT * FROM vw_ParticipantsByInstitution;
SELECT * FROM vw_Supervisors;
SELECT * FROM vw_NominationsLessThan3;
