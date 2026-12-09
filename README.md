# ProvaAPI - Base preparada (.NET 10)

Estrutura em 4 camadas baseada nos repositorios da disciplina (`2026_2_Uniaraxa` e `2026_2_web`):

- `ProvaAPI.Domain`: Entidades (`Entities/`), Interfaces de repositorio (`Interfaces/`) e Validacoes customizadas (`Validations/`).
- `ProvaAPI.Infra`: Repositorios (`ItemRepository` em memoria pronto para uso imediato e `ItemSqlRepository` pronto para SQL Server).
- `ProvaAPI.Service`: Regras de negocio e servicos (`IItemService` / `ItemService`).
- `ProvaAPI.API`: Controllers (`ItemController`), injecao de dependencia (`Program.cs`), Swagger (`/swagger`) e arquivo `.http`.

## Como rodar
1. Abra `ProvaAPI.slnx` no Visual Studio (ou execute `dotnet run --project ProvaAPI.API`).
2. Acesse o Swagger em `/swagger` (ambiente `Development`).

## Modo banco de dados (SQL Server)
1. Execute `database.sql` no SQL Server.
2. Ajuste a `ConnectionStrings:DefaultConnection` em `ProvaAPI.API/appsettings.json` se necessario.
3. Em `ProvaAPI.API/Program.cs`, comente `ItemRepository` e descomente o bloco `ItemSqlRepository`.

## Como adaptar na prova (nova entidade)
1. **Domain**: crie a entidade em `Entities/` e a interface `I<Entidade>Repository` em `Interfaces/`.
2. **Infra**: crie `<Entidade>Repository` (em memoria) e/ou `<Entidade>SqlRepository` (SQL) usando `Item*` como modelo.
3. **Service**: crie `I<Entidade>Service` e `<Entidade>Service` em `Services/`.
4. **API**: crie `<Entidade>Controller` em `Controllers/` e registre no `Program.cs`:
   ```csharp
   builder.Services.AddScoped<I<Entidade>Repository, <Entidade>Repository>();
   builder.Services.AddScoped<I<Entidade>Service, <Entidade>Service>();
   ```
5. Atualize `database.sql` e o arquivo `ProvaAPI.API.http` com os novos endpoints.

## O que ja vem pronto
- CRUD completo (GET/POST/PUT/DELETE) + busca por nome.
- Validacao de ModelState no controller.
- Middleware global de excecao (`Middlewares/GlobalExceptionMiddleware.cs`).
- CORS liberado (`AllowAll`) para facilitar teste.
- Endpoint de health: `GET /health`.
- Exemplo de validacoes: DataAnnotations + atributos customizados (`Validations/`).
