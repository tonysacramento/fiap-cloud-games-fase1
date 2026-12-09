# FIAP Cloud Games (FCG)

API REST em .NET 8 para cadastro de usuários e biblioteca de jogos adquiridos.
Tech Challenge, Fase 1, da Pós Tech em Arquitetura de Sistemas .NET (FIAP).

> 🚧 Em construção. O README completo, com objetivos e instruções detalhadas, será escrito ao final do projeto.

## Estrutura

```
src/
  FCG.Api             controllers, middleware, autenticação e Swagger
  FCG.Application     casos de uso
  FCG.Domain          agregados e regras de negócio (Usuário, Jogo, Promoção, Biblioteca)
  FCG.Infrastructure  banco de dados (EF Core), repositórios e JWT
tests/
  FCG.Domain.Tests    testes unitários do domínio (TDD)
```

## Como rodar localmente

Pré-requisitos: .NET 8 SDK e Docker Desktop.

1. Copie `.env.example` para `.env` e defina a senha do SQL Server.
2. Suba o banco:
   ```bash
   docker compose up -d
   ```
3. Rode a API:
   ```bash
   dotnet run --project src/FCG.Api
   ```
4. Abra o Swagger em http://localhost:5000/swagger

## Testes

```bash
dotnet test
```
