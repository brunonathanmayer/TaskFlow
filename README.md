# TaskFlow - Gerenciamento de Tarefas Pessoais

O **TaskFlow** é uma aplicação web desenvolvida como parte do Projeto Integrador do curso de Análise e Desenvolvimento de Sistemas do Centro Universitário FAI - UCEFF.

O sistema tem como objetivo facilitar a organização de tarefas pessoais por meio de uma interface simples e intuitiva.

## Funcionalidades

- Cadastro de tarefas com título obrigatório e descrição opcional.
- Visualização das tarefas cadastradas.
- Edição de título e descrição.
- Alteração do status entre pendente e concluída.
- Exclusão de tarefas com confirmação.
- Filtragem de tarefas por situação: Todas, Pendentes e Concluídas.
- Armazenamento persistente dos registros em banco de dados SQLite.

## Tecnologias utilizadas

- C#
- .NET 10
- ASP.NET Core Razor Pages
- Entity Framework Core
- SQLite
- Bootstrap
- Git e GitHub

## Requisitos para execução

- .NET 10 SDK.
- Visual Studio 2022 ou versão compatível com .NET 10, com suporte a desenvolvimento ASP.NET Core.
- Pacotes NuGet definidos no arquivo do projeto.
- Ferramentas de migrations do Entity Framework Core compatíveis com a versão utilizada.

## Como executar

1. Clone o repositório ou baixe seu conteúdo.
2. Abra a solução `TaskFlow.slnx` no Visual Studio.
3. Restaure os pacotes NuGet, caso o Visual Studio não faça isso automaticamente.
4. Defina o projeto `TaskFlow` como projeto de inicialização.
5. Abra o Console do Gerenciador de Pacotes do NuGet.
6. Selecione o projeto `TaskFlow` como projeto padrão no console.
7. Execute o comando `Update-Database` para aplicar as migrations e criar o banco SQLite.
8. Inicie a aplicação pelo Visual Studio, utilizando o perfil HTTPS configurado no projeto.

O endereço local será exibido pelo Visual Studio após a inicialização da aplicação.

**Observação:** o arquivo `taskflow.db` não é versionado no GitHub. Cada ambiente deve criar seu próprio banco por meio das migrations.

## Estrutura do projeto

- `TaskFlow/Models`: modelo da entidade Tarefa.
- `TaskFlow/Data`: contexto de acesso ao banco de dados.
- `TaskFlow/Migrations`: migrations do Entity Framework Core.
- `TaskFlow/Pages`: páginas Razor e lógica de processamento.
- `TaskFlow/wwwroot`: arquivos estáticos da aplicação.
- `Documentacao`: relatório acadêmico e materiais de documentação.

## Documentação

O relatório completo do Projeto Integrador está disponível na pasta `Documentacao`, contendo planejamento, requisitos, diagramas UML, modelo entidade-relacionamento, capturas de tela, explicações técnicas e resultados dos testes.

## Apresentação do Projeto (Pitch)

O vídeo apresenta o funcionamento do TaskFlow, suas principais funcionalidades, as tecnologias utilizadas e os resultados alcançados durante o desenvolvimento.

**Assista à apresentação:** [TaskFlow - Projeto Integrador](https://drive.google.com/file/d/1dyjAWJSV_tZfGcrdrqe7aeFIYZoqE5DN/view?usp=sharing)

**Duração:** 7 minutos e 3 segundos.

## Autor

Projeto acadêmico desenvolvido por Bruno Nathan Mayer.

Curso de Análise e Desenvolvimento de Sistemas - Centro Universitário FAI / UCEFF.

2026.
