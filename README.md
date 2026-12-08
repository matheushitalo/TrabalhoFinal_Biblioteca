# Biblioteca

**Integrante(s):** _Matheus Hitalo Braz Rodrigues_, _Kaua Diego Santana Correa_
**Domínio:** Biblioteca — Autor (1) → Livro (N)

## Sobre o projeto

Aplicação web para cadastro de autores e livros, desenvolvida como trabalho prático da disciplina de Desenvolvimento em C# e .NET Core (Sistemas de Informação — UNIPAM). Possui interface web com CRUD completo das duas entidades e uma API REST para os mesmos recursos.

- **Autor:** Id, Nome, Nacionalidade, DataNascimento
- **Livro:** Id, Titulo, AnoPublicacao, Preco, AutorId

## Arquitetura

- **Biblioteca.Domain** — entidades, interfaces de repositório e exceções de negócio
- **Biblioteca.Infrastructure** — DbContext, mapeamentos, migrations e repositórios
- **Biblioteca.Application** — serviços com as regras de negócio
- **Biblioteca.Web** — controllers MVC, views Razor e endpoints da API REST

## Regras de negócio

- Autor com livros vinculados não pode ser excluído
- Data de nascimento do autor não pode ser futura
- Preço do livro não pode ser negativo
- Ano de publicação deve estar entre 1450 e o ano atual
- O autor do livro precisa existir
- Um autor não pode ter dois livros com o mesmo título

## API REST

| Método | Rota |
|---|---|
| GET | `/api/livros` |
| GET | `/api/livros/{id}` |
| POST | `/api/livros` |
| PUT | `/api/livros/{id}` |
| DELETE | `/api/livros/{id}` |

Os mesmos endpoints estão disponíveis em `/api/autores`.

**POST** `/api/livros`
```json
{
  "titulo": "Dom Casmurro",
  "anoPublicacao": 1899,
  "preco": 39.90,
  "autorId": 1
}
```

**PUT** `/api/livros/1`
```json
{
  "titulo": "Dom Casmurro (Edição Comentada)",
  "anoPublicacao": 1899,
  "preco": 54.90,
  "autorId": 1
}
```

## Tecnologias

- C# / .NET 8
- ASP.NET Core MVC (Razor e Tag Helpers)
- Entity Framework Core 8 (Code-First e Migrations)
- PostgreSQL (Npgsql)
- Swagger (Swashbuckle)
- Bootstrap 5
