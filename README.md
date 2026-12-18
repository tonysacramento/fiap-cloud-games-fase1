# FIAP Cloud Games (FCG)

[![CI](https://github.com/tonysacramento/fiap-cloud-games-fase1/actions/workflows/ci.yml/badge.svg)](https://github.com/tonysacramento/fiap-cloud-games-fase1/actions/workflows/ci.yml)

API REST em **.NET 8** para cadastro de usuários e biblioteca de jogos digitais, primeira fase da plataforma de jogos para estudantes da FIAP.
Tech Challenge, Fase 1, da Pós Tech em Arquitetura de Sistemas .NET.

**Nesta fase:** cadastro e login com JWT, dois perfis de acesso (Usuário e Administrador), cadastro de jogos e promoções, catálogo com preço promocional e biblioteca de jogos adquiridos.
**Próximas fases:** venda de jogos (com pagamento) e gestão de servidores para partidas online.

## Sumário

- [Domínio (DDD)](#domínio-ddd)
- [Arquitetura](#arquitetura)
- [Tecnologias](#tecnologias)
- [Como rodar localmente](#como-rodar-localmente)
- [Endpoints e perfis de acesso](#endpoints-e-perfis-de-acesso)
- [Regras de negócio](#regras-de-negócio)
- [Erros, segurança e logs](#erros-segurança-e-logs)
- [Testes e TDD](#testes-e-tdd)
- [Decisões e fases futuras](#decisões-e-fases-futuras)

## Domínio (DDD)

A modelagem foi feita com **Event Storming** dos dois fluxos pedidos (criação de usuários e criação de jogos), no Miro:
**[Board do Event Storming no Miro](https://miro.com/app/board/uXjVEIen35w=/)**

### Bounded contexts

| Contexto | Agregados | Responsabilidade |
| --- | --- | --- |
| **Conta** | `Usuario`, `Biblioteca` | Cadastro, autenticação, perfis, ciclo de vida da conta e jogos adquiridos |
| **Loja** | `Jogo`, `Promocao` | Jogos à venda, promoções e o read model **Catálogo de Jogos** |
| Vendas | (fase futura) | Compra e pagamento |
| Partidas | (fase futura) | Servidores para partidas online |

**Context map:** a Conta depende da Loja apenas pelo **Id do jogo**. A biblioteca guarda o Id e a data da aquisição, sem chave estrangeira entre os contextos. Na leitura (Minha Biblioteca), o nome do jogo é buscado na Loja numa única consulta.

### Linguagem ubíqua

| Termo | Significado |
| --- | --- |
| Cliente | Visitante sem conta; vê o Catálogo |
| Usuário | Quem tem conta e fez login |
| Administrador | Usuário promovido; cadastra jogos, cria promoções e gere usuários |
| Loja | A vitrine: todos os jogos, iguais para todos |
| Biblioteca | Os jogos que **um** usuário já adquiriu |
| Aquisição | Entrada de um jogo na biblioteca (na Fase 1 não há pagamento; "venda" é da próxima fase) |
| Promoção vigente | Promoção cujo período inclui o dia de hoje |

## Arquitetura

Monolito em quatro camadas, com o domínio no centro e sem dependências externas:

```mermaid
flowchart LR
    Api["FCG.Api<br/>controllers, porteiro JWT,<br/>middleware de erros, logs, Swagger"]
    App["FCG.Application<br/>casos de uso<br/>(a ordem dos passos)"]
    Dom["FCG.Domain<br/>agregados e regras<br/>de negócio"]
    Infra["FCG.Infrastructure<br/>EF Core + SQL Server,<br/>repositórios, JWT, hash"]
    Api --> App --> Dom
    Infra --> App
    Infra --> Dom
    Api -. registra .-> Infra
```

- **Domain**: regras de negócio puras (domínio rico: `private set`, coleções somente leitura, objetos criados só por métodos que validam).
- **Application**: casos de uso que orquestram o domínio e conversam com o banco por interfaces (`IUsuarioRepositorio`, `IUnidadeDeTrabalho`, `IRelogio`...).
- **Infrastructure**: implementações dessas interfaces com EF Core, PBKDF2 para senhas e geração do JWT.
- **Api**: valida o token, aplica as permissões por perfil e transforma exceções em respostas HTTP.

```
src/
  FCG.Api              controllers, middlewares, autenticação e Swagger
  FCG.Application      casos de uso e interfaces (portas)
  FCG.Domain           agregados: Usuario, Biblioteca, Jogo, Promocao
  FCG.Infrastructure   EF Core, migrations, repositórios, JWT, hasher, seed do admin
tests/
  FCG.Domain.Tests          testes unitários do domínio (TDD)
  FCG.Application.Tests     testes dos casos de uso (repositórios falsos em memória)
  FCG.Infrastructure.Tests  testes do hasher e do gerador de JWT
  FCG.Api.Tests             testes de integração (API real + banco em memória)
```

## Tecnologias

| Item | Escolha |
| --- | --- |
| Plataforma | .NET 8, ASP.NET Core (Controllers) |
| Banco | SQL Server 2022 no Docker, EF Core 8 com migrations |
| Autenticação | JWT (HMAC-SHA256), perfis Usuário e Administrador |
| Senhas | Hash PBKDF2 (`PasswordHasher` do ASP.NET Core Identity) |
| Documentação | Swagger (Swashbuckle) com o cadeado do JWT |
| Logs | Logs estruturados em JSON (console do .NET) |
| Testes | xUnit, `WebApplicationFactory`, EF Core InMemory |
| CI | GitHub Actions: build e testes em cada push e PR |

## Como rodar localmente

**Pré-requisitos:** .NET 8 SDK, Docker Desktop e Git.

1. **Clonar e subir o SQL Server**

   ```bash
   git clone https://github.com/tonysacramento/fiap-cloud-games-fase1.git
   cd fiap-cloud-games-fase1
   cp .env.example .env        # edite e defina MSSQL_SA_PASSWORD
   docker compose up -d
   dotnet tool restore         # instala o dotnet-ef deste projeto
   ```

2. **Configurar os segredos** (ficam nos User Secrets, fora do Git):

   ```bash
   dotnet user-secrets set "ConnectionStrings:FcgDatabase" "Server=localhost,1433;Database=FcgDb;User Id=sa;Password=<SENHA_DO_ENV>;TrustServerCertificate=True" --project src/FCG.Api
   dotnet user-secrets set "AdministradorInicial:Senha" "<SENHA_FORTE_DO_ADMIN>" --project src/FCG.Api
   dotnet user-secrets set "Jwt:Chave" "<TEXTO_ALEATORIO_COM_32_OU_MAIS_CARACTERES>" --project src/FCG.Api
   ```

   A API **não sobe** sem `Jwt:Chave` com pelo menos 32 caracteres.

3. **Rodar a API**

   ```bash
   dotnet run --project src/FCG.Api
   ```

   Na partida, a API aplica as migrations pendentes e cria o primeiro administrador (`admin@fcg.com.br`, com a senha dos User Secrets), se ainda não existir.

4. Abrir o **Swagger** em http://localhost:5000/swagger, fazer login em `POST /api/usuarios/login`, copiar o `token` e colar no botão **Authorize**.

## Endpoints e perfis de acesso

| Método e rota | Acesso | O que faz |
| --- | --- | --- |
| `POST /api/usuarios` | Público | Cria a conta (perfil Usuário) e a biblioteca vazia |
| `POST /api/usuarios/login` | Público | Devolve o token JWT |
| `GET /api/jogos` | Público | Catálogo com preço final quando há promoção vigente |
| `GET /api/minha-biblioteca` | Logado | Jogos adquiridos por quem está logado |
| `POST /api/minha-biblioteca/jogos` | Logado | Adquire um jogo (sem pagamento na Fase 1) |
| `POST /api/jogos` | Administrador | Cadastra um jogo |
| `POST /api/promocoes` | Administrador | Cria uma promoção para um jogo |
| `GET /api/admin/usuarios/inativos` | Administrador | Lista os inativos e a data a partir da qual podem ser excluídos |
| `POST /api/admin/usuarios/{id}/promover` | Administrador | Promove a Administrador |
| `POST /api/admin/usuarios/{id}/inativar` | Administrador | Inativa a conta |
| `POST /api/admin/usuarios/{id}/reativar` | Administrador | Reativa a conta (até 6 meses) |
| `DELETE /api/admin/usuarios/{id}` | Administrador | Exclui usuário e biblioteca (após 6 meses inativo) |

"Logado" inclui o Administrador: ele também é um usuário e mantém a própria biblioteca. O Id de quem está logado vem **sempre do token** (claim `sub`), nunca do corpo da requisição.

## Regras de negócio

**Usuário**
- Senha forte: mínimo de 8 caracteres, com letras, números e caracteres especiais, sem espaços.
- E-mail em formato válido e único.
- Login recusado com a **mesma mensagem** para e-mail inexistente e senha errada; só quem acerta a senha fica sabendo que a conta está inativa.
- O primeiro administrador nasce pelo seed; os demais são promovidos por um administrador.
- O administrador não pode inativar a si mesmo, o que garante que o sistema nunca fica sem administrador.
- Reativação só até 6 meses de inatividade; exclusão só a partir de 6 meses (LGPD: o histórico é guardado nesse prazo, e a exclusão remove usuário e biblioteca).

**Jogo e promoção**
- Nome do jogo obrigatório e único, sem diferenciar maiúsculas e ignorando espaços nas pontas (`" zelda "` = `"Zelda"`).
- Preço nunca negativo; R$ 0,00 é permitido (jogo gratuito).
- Desconto inteiro de 1% a 99%; início nunca no passado; fim igual ou posterior ao início (promoção de um dia é permitida).
- Sem datas sobrepostas no mesmo jogo: terminar no dia 31 e outra começar no dia 31 conflita; começar no dia 1 não.

**Biblioteca**
- O mesmo jogo não pode ser adquirido duas vezes pelo mesmo usuário; adquirir um jogo nunca remove os anteriores.

## Erros, segurança e logs

| Situação | Resposta |
| --- | --- |
| Regra de negócio quebrada | **400**, com a mensagem da regra |
| Login recusado, ou requisição sem token válido | **401** |
| Token válido, mas sem o perfil exigido | **403** |
| Recurso inexistente (ex.: jogo) | **404** |
| Erro inesperado | **500**, com mensagem genérica; o detalhe técnico vai só para o log |

As respostas de erro seguem o formato **ProblemDetails** (`status`, `title`, `detail`).
Senhas são guardadas apenas como hash PBKDF2; segredos (senha do banco, senha do admin, chave do JWT) ficam nos User Secrets e no `.env`, ambos fora do Git.

Cada requisição gera um **log estruturado** em JSON com `Metodo`, `Caminho`, `StatusCode` e `DuracaoMs`. Recusas de regra ficam como Warning com o `Motivo`; o login recusado é registrado sem o e-mail digitado.

## Testes e TDD

```bash
dotnet test
```

| Projeto | Testes | O que cobre |
| --- | --- | --- |
| `FCG.Domain.Tests` | 52 | Regras dos agregados, incluindo as fronteiras (6 meses, R$ 0,00, promoção de um dia, virada do ano) |
| `FCG.Application.Tests` | 44 | Casos de uso e read models, com repositórios falsos em memória |
| `FCG.Infrastructure.Tests` | 8 | Hash de senha e geração do JWT |
| `FCG.Api.Tests` | 11 | Integração: rotas, permissões (401/403), códigos de erro e Swagger |

Todo o domínio e os casos de uso foram feitos com **TDD**: cada funcionalidade tem um commit `TDD (vermelho)`, com o teste falhando, seguido de um `TDD (verde)`, com o código que o faz passar. O GitHub Actions confirma cada etapa.

## Decisões e fases futuras

- **Aquisição sem preço na Fase 1:** a promoção aparece no Catálogo (mostrar o preço não é vender); o pagamento entra na fase de Vendas.
- **Catálogo público:** a vitrine é aberta para atrair quem ainda não tem conta.
- **Vigência da promoção conferida na leitura**, sem job agendado.

Ficaram para fases futuras (hotspots do Event Storming): recuperação de senha, bloqueio após tentativas de login, promoção para vários jogos ou pacotes, descrição, faixa etária e capa do jogo, histórico de buscas.
