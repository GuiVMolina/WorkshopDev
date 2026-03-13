CREATE DATABASE WorkshopDB
GO

USE WorkshopDB
GO

CREATE TABLE Usuario (
	UsuarioID			INT PRIMARY KEY IDENTITY,
	Nome				VARCHAR(100) NOT NULL,
	Email				VARCHAR(100) UNIQUE NOT NULL,
	Senha				VARBINARY(32) NOT NULL,
	TipoUsuario			VARCHAR(50) NOT NULL,
	StatusUsuario		BIT DEFAULT 1 NOT NULL
)
GO

CREATE TABLE Evento (
	EventoID			INT PRIMARY KEY IDENTITY,
	Nome				VARCHAR(100) NOT NULL,
	DataEvento			DATETIME NOT NULL,
	LocalEvento			VARCHAR(255) NOT NULL,
	StatusEvento		BIT DEFAULT 1 NOT NULL
)
GO

CREATE TABLE Inscricao (
	InscricaoID			INT PRIMARY KEY IDENTITY,
	UsuarioID			INT FOREIGN KEY REFERENCES Usuario(UsuarioID),
	EventoID			INT FOREIGN KEY REFERENCES Evento(EventoID)
)
GO

CREATE TRIGGER trg_ExclusaoUsuario
ON Usuario
INSTEAD OF DELETE
AS
BEGIN
	UPDATE us SET StatusUsuario = 0
	FROM Usuario us
	INNER JOIN deleted d
		ON d.UsuarioID = us.UsuarioID
END
GO

CREATE TRIGGER trg_ExclusaoEvento
ON Evento
INSTEAD OF DELETE
AS
BEGIN
	UPDATE p SET StatusEvento = 0
	FROM Evento p
	INNER JOIN deleted d
		ON d.EventoID = p.EventoID
END
GO

INSERT INTO Usuario (Nome, Email, Senha, TipoUsuario, StatusUsuario)
VALUES 
('Ana Silva', 'ana.silva@email.com', HASHBYTES('SHA2_256', 'SenhaSegura123'), 'Administrador', 1),
('Carlos Oliveira', 'carlos.o@email.com', HASHBYTES('SHA2_256', 'Workshop2024'), 'Palestrante', 1),
('Mariana Costa', 'mariana.c@email.com', HASHBYTES('SHA2_256', 'User123456'), 'Participante', 1),
('João Pereira', 'joao.p@email.com', HASHBYTES('SHA2_256', 'MinhaSenha99'), 'Participante', 1),
('Beatriz Souza', 'beatriz.s@email.com', HASHBYTES('SHA2_256', 'DevMaster!'), 'Organizador', 1);

INSERT INTO Evento (Nome, DataEvento, LocalEvento, StatusEvento)
VALUES 
('Workshop de SQL Server', '2024-05-15 09:00:00', 'Auditório Central - Bloco A', 1),
('Introdução ao Power BI', '2024-06-10 14:00:00', 'Sala de Treinamento 02', 1),
('Segurança Cibernética na Nuvem', '2024-07-22 19:30:00', 'Plataforma Online (Zoom)', 1),
('Desenvolvimento Web com React', '2024-08-05 08:30:00', 'Laboratório de Informática 05', 1);

INSERT INTO Inscricao (UsuarioID, EventoID)
VALUES 
(3, 1), -- Mariana no Workshop de SQL
(4, 1), -- João no Workshop de SQL
(3, 2), -- Mariana no Power BI
(2, 3), -- Carlos no Workshop de Nuvem
(1, 4), -- Ana no Workshop de React
(4, 2); -- João no Power BI

-- Usuários Ativos
SELECT Nome, Email, TipoUsuario 
FROM Usuario 
WHERE StatusUsuario = 1;

-- Participantes e eventos
SELECT 
    U.Nome AS NomeParticipante, 
    E.Nome AS NomeEvento, 
    E.DataEvento
FROM Inscricao I
INNER JOIN Usuario U ON I.UsuarioID = U.UsuarioID
INNER JOIN Evento E ON I.EventoID = E.EventoID;