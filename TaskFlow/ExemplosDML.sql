
-- TASKFLOW
-- Exemplos SQL equivalentes às operações do sistema.
-- Apenas para documentação. Não executar no banco.

-- 1. INSERT: cadastrar uma nova tarefa
INSERT INTO "Tarefas"
    ("Titulo", "Descricao", "DataCriacao", "Concluida")
VALUES
    ('Estudar C#',
     'Revisar os conceitos de ASP.NET Core',
     '2026-11-12 08:00:00',
     0);

-- 2. SELECT: consultar as tarefas cadastradas
SELECT "Id", "Titulo", "Descricao", "DataCriacao", "Concluida"
FROM "Tarefas"
ORDER BY "DataCriacao" DESC;

-- 3. UPDATE: alterar o status de uma tarefa
UPDATE "Tarefas"
SET "Concluida" = 1
WHERE "Id" = 1;

-- 4. DELETE: excluir uma tarefa
DELETE FROM "Tarefas"
WHERE "Id" = 1;
