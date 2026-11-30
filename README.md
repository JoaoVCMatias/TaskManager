# TaskManager

API REST de gerenciamento de tarefas em **ASP.NET Core**, criada como **modelo simples de como organizar testes unitários e de integração** em um projeto .NET.

A aplicação em si é intencionalmente pequena (um CRUD de tarefas): o foco do projeto é mostrar, de forma didática, **como estruturar o código para que ele seja testável** e **como escrever os dois tipos de teste** com xUnit.

## Stack

- .NET 9 / ASP.NET Core (Controllers)
- Entity Framework Core + SQLite
- xUnit
- `WebApplicationFactory` (Microsoft.AspNetCore.Mvc.Testing) para testes de integração
- Swagger UI para explorar a API

## Funcionalidades

- CRUD de tarefas (`/api/tasks`)
- Filtros por **status** (`Pending`, `InProgress`, `Done`) e **prioridade** (`Low`, `Medium`, `High`)
- Paginação (`page`, `pageSize`)
- Validação de entrada (DataAnnotations) e regra de negócio (data de vencimento não pode estar no passado)

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/tasks?status=&priority=&page=1&pageSize=10` | Lista tarefas com filtros e paginação |
| GET | `/api/tasks/{id}` | Busca uma tarefa |
| POST | `/api/tasks` | Cria uma tarefa |
| PUT | `/api/tasks/{id}` | Atualiza uma tarefa |
| DELETE | `/api/tasks/{id}` | Remove uma tarefa |

## Estrutura

```
TaskManager/                      # API
├── Controllers/                  # Endpoints HTTP
├── Services/                     # Regras de negócio
├── Repositories/                 # Acesso a dados (EF Core)
│   └── Interfaces/ITaskRepository.cs
├── Data/                         # DbContext e migrations
├── Models/                       # Entidades
└── DTOs/                         # Contratos de entrada/saída

xUnitTaskManager/TestTaskManager/ # Testes
├── Unit/                         # Testes unitários do TaskService
├── Integration/                  # Testes de integração dos endpoints
└── Fakes/                        # Implementações falsas usadas nos testes
```

## Como executar

Pré-requisito: [.NET 9 SDK](https://dotnet.microsoft.com/download).

```bash
git clone <url-do-repositorio>
cd TaskManager
dotnet run --project TaskManager
```

O banco SQLite (`TaskManager/taskmanager.db`) é criado automaticamente na primeira execução: a aplicação aplica as migrations ao iniciar.

Acesse o Swagger em **http://localhost:5115/swagger**.

## Como rodar os testes

Na raiz do repositório:

```bash
dotnet test
```

Rodar apenas um tipo de teste:

```bash
dotnet test --filter "FullyQualifiedName~TestTaskManager.Unit"
dotnet test --filter "FullyQualifiedName~TestTaskManager.Integration"
```

No **VS Code** (com a extensão C# Dev Kit), os testes também podem ser executados e depurados pelo **Test Explorer** (ícone de frasco na barra lateral) ou pelos ícones ▶ ao lado de cada `[Fact]`.

Para gerar o relatório de cobertura de código:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Como os testes estão organizados

O projeto usa duas camadas de teste, cada uma com um papel diferente:

| | Unitários (`Unit/`) | Integração (`Integration/`) |
|---|---|---|
| **Pergunta que responde** | As regras de negócio estão corretas? | A rota, a validação, o JSON e o banco estão ligados corretamente? |
| **O que executa** | `TaskService` diretamente | A API real, via HTTP |
| **Banco de dados** | Nenhum (`FakeTaskRepository` em memória) | SQLite temporário, apagado ao final |
| **Velocidade** | Milissegundos | Mais lento (sobe a aplicação) |

### Testes unitários

O `TaskService` não depende do banco, e sim da interface `ITaskRepository`. Na aplicação, essa interface é implementada pelo `EfTaskRepository` (SQLite); nos testes, por um `FakeTaskRepository` que guarda os dados em um dicionário:

```csharp
var service = new TaskService(new FakeTaskRepository());
```

Assim, as regras do service (trim do título, status inicial, validação da data, filtros e paginação) são testadas de forma isolada e rápida, sem tocar em banco algum. Essa troca só é possível porque o código usa **injeção de dependência**.

### Testes de integração

O `CustomWebApplicationFactory` usa o `WebApplicationFactory<Program>` para subir a API completa em memória, trocando apenas a connection string para um arquivo SQLite temporário. Os testes fazem requisições HTTP reais (`POST`, `GET`, `PUT`, `DELETE`) e verificam os códigos de status (201, 200, 204, 400, 404) e as respostas.

### Boas práticas aplicadas

- Nomes de teste no formato `Metodo_Cenario_ResultadoEsperado`
- Padrão **Arrange → Act → Assert**
- Regras e casos-limite nos testes unitários; poucos testes por rota na integração
- Cada execução de teste de integração usa um banco isolado, sem afetar o banco de desenvolvimento
