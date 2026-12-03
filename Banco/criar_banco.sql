-- Modelo neutro para testar a infraestrutura. Professor: substituir pelas tabelas do enunciado.
CREATE TABLE IF NOT EXISTS Ambiente (Id INTEGER PRIMARY KEY, Descricao TEXT NOT NULL);
INSERT OR IGNORE INTO Ambiente VALUES (1, 'SQLite pronto');
