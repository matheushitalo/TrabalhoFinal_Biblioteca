# Biblioteca — Trabalho Prático C# / .NET Core

## 1. Identificação

| Campo | Valor |
|---|---|
| **Integrante(s)** | _[Nome Completo do Aluno 1]_ <br> _[Nome Completo do Aluno 2 — se dupla]_ |
| **Disciplina** | Desenvolvimento em C# e .NET Core — Sistemas de Informação (UNIPAM) |
| **Domínio escolhido** | **Biblioteca** — `Autor` (1) → `Livro` (N) |

### Entidades

| Entidade | Propriedades | Observação |
|---|---|---|
| **Autor** (pai) | `Id`, `Nome`, `Nacionalidade`, `DataNascimento` | Campo de data usado em regra de negócio |
| **Livro** (filha) | `Id`, `Titulo`, `AnoPublicacao`, `Preco`, `AutorId` (FK) | Campos numéricos usados em regras de negócio |

---

## 2. Comandos de Execução

### Pré-requisitos
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL rodando em `localhost:5432` com usuário `postgres` / senha `postgres`
  (ajuste em `src/Biblioteca.Web/appsettings.json` se o seu for diferente)

String de conexão usada (`appsettings.json`):
```
Host=localhost;Port=5432;Database=trabalho_dotnet;Username=postgres;Password=postgres
```

> Opcional — subir um PostgreSQL com Docker:
> ```bash
> docker run --name pg-trabalho -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres:16
> ```

### Passo a passo (na raiz do repositório)

```bash
# 1. Restaurar pacotes NuGet e a ferramenta dotnet-ef (definida em .config/dotnet-tools.json)
dotnet restore
dotnet tool restore

# 2. Aplicar as migrations (cria o banco "trabalho_dotnet" e as tabelas Autores e Livros)
dotnet ef database update --project src/Biblioteca.Infrastructure --startup-project src/Biblioteca.Web

# 3. Iniciar a aplicação
dotnet run --project src/Biblioteca.Web
```

> Se preferir usar o `dotnet-ef` global: `dotnet tool install --global dotnet-ef --version 8.0.11`

### Endereços
| Recurso | URL |
|---|---|
| Interface Web (MVC) | http://localhost:5080 |
| Swagger (API REST) | http://localhost:5080/swagger |

### (Opcional) Criar uma nova migration
```bash
dotnet ef migrations add NomeDaMigration --project src/Biblioteca.Infrastructure --startup-project src/Biblioteca.Web
```

---

## 3. Exemplos de Requisição JSON

> ⚠️ Cadastre **pelo menos um autor** antes de criar livros (pela tela **Autores** ou via `POST /api/autores`).
> Há também o arquivo pronto [`src/Biblioteca.Web/Biblioteca.Web.http`](src/Biblioteca.Web/Biblioteca.Web.http) para executar no VS Code (REST Client) / Visual Studio / Rider.

### Pré-requisito — criar um autor
`POST /api/autores`
```json
{
  "nome": "Machado de Assis",
  "nacionalidade": "Brasileira",
  "dataNascimento": "1839-06-21"
}
```

### POST — criar livro
`POST /api/livros` → **201 Created** (com header `Location: /api/Livros/{id}`)
```json
{
  "titulo": "Dom Casmurro",
  "anoPublicacao": 1899,
  "preco": 39.90,
  "autorId": 1
}
```

Resposta:
```json
{
  "id": 1,
  "titulo": "Dom Casmurro",
  "anoPublicacao": 1899,
  "preco": 39.90,
  "autorId": 1,
  "autorNome": "Machado de Assis"
}
```

### PUT — atualizar livro
`PUT /api/livros/1` → **200 OK**
```json
{
  "titulo": "Dom Casmurro (Edição Comentada)",
  "anoPublicacao": 1899,
  "preco": 54.90,
  "autorId": 1
}
```

### Exemplo de erro de regra de negócio
`POST /api/livros` com `"preco": -10` → **400 Bad Request**
```json
{ "erro": "O preço do livro não pode ser negativo." }
```

### Endpoints da API

| Método | Rota | Retornos |
|---|---|---|
| GET | `/api/livros` | 200 OK |
| GET | `/api/livros/{id}` | 200 OK · 404 Not Found |
| POST | `/api/livros` | 201 Created · 400 Bad Request |
| PUT | `/api/livros/{id}` | 200 OK · 400 Bad Request · 404 Not Found |
| DELETE | `/api/livros/{id}` | 204 No Content · 404 Not Found |
| GET / POST / PUT / DELETE | `/api/autores[/{id}]` | Mesmo padrão (entidade pai — opcional) |

---

## 4. Arquitetura

```
Biblioteca.sln
└── src/
    ├── Biblioteca.Domain          (Class Library — sem dependências)
    │   ├── Entities/              Autor, Livro
    │   ├── Interfaces/            IRepository<T>, IAutorRepository, ILivroRepository
    │   └── Exceptions/            RegraNegocioException, EntidadeNaoEncontradaException
    │
    ├── Biblioteca.Infrastructure  (Class Library → Domain)
    │   ├── Data/                  BibliotecaDbContext
    │   ├── Mappings/              AutorMap, LivroMap (Fluent API, relacionamento 1:N)
    │   ├── Repositories/          Repository<T>, AutorRepository, LivroRepository
    │   └── Migrations/            Code-First para PostgreSQL (Npgsql)
    │
    ├── Biblioteca.Application     (Class Library → Domain)
    │   ├── Interfaces/            IAutorService, ILivroService
    │   └── Services/              AutorService, LivroService (regras de negócio)
    │
    └── Biblioteca.Web             (ASP.NET Core MVC → Application, Infrastructure)
        ├── Controllers/           HomeController, AutoresController, LivrosController (MVC)
        ├── Controllers/Api/       AutoresController, LivrosController ([ApiController])
        ├── Models/ViewModels/     AutorFormViewModel, LivroFormViewModel
        ├── Models/Api/            DTOs de request/response da API
        └── Views/                 Razor (.cshtml) com Tag Helpers
```

## 5. Regras de Negócio (camada `Application/Services`)

Todas lançam `RegraNegocioException`, tratada nos Controllers (mensagem na tela no MVC e **400 Bad Request** na API):

1. **Não é permitido excluir um Autor que possua Livros vinculados** (`AutorService.ExcluirAsync`).
2. **Data de nascimento do autor não pode ser futura** (`AutorService`).
3. **Preço do livro não pode ser negativo** (`LivroService`).
4. **Ano de publicação deve estar entre 1450 e o ano atual** — não aceita ano futuro (`LivroService`).
5. **O autor informado no livro precisa existir** (`LivroService`).
6. **Um mesmo autor não pode ter dois livros com o mesmo título** (`LivroService`).

Além disso, a FK `Livros.AutorId` está configurada com `DeleteBehavior.Restrict` no banco.

## 6. Tecnologias
- .NET 8 / ASP.NET Core MVC (Razor + Tag Helpers)
- Entity Framework Core 8 (Code-First + Migrations)
- PostgreSQL (Npgsql.EntityFrameworkCore.PostgreSQL)
- Swagger (Swashbuckle) para testes da API
- Bootstrap 5 (via CDN)
