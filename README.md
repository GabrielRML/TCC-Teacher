# TeacherAPI - Gerenciamento de Professores

API REST em .NET 10 para gerenciamento de professores usando Firebase Cloud Firestore.

## Visao Geral da Estrutura

O projeto segue separacao por camadas inspirada em Clean Architecture e DDD:

- `TeacherAPI.API`
  - Camada de apresentacao.
  - Controllers HTTP, configuracao da aplicacao e DI.
- `TeacherAPI.Application`
  - Casos de uso da aplicacao (services).
  - DTOs, validacoes (FluentValidation) e modelos de resposta.
- `TeacherAPI.Domain`
  - Regras de negocio.
  - Entidade/agregado `Professor`, value objects e contratos de repositorio.
- `TeacherAPI.Infrastructure`
  - Acesso a dados no Firestore.
  - Implementacao de repositorio e configuracao de conexao.

## Requisitos

- .NET SDK 10
- Projeto Firebase com Firestore habilitado
- Arquivo de Service Account JSON

## Configurando Conexao com Firebase

A conexao esta centralizada em `TeacherAPI.API/appsettings.json`.

Exemplo:

```json
{
  "Firestore": {
    "ProjectId": "SEU_PROJECT_ID",
    "ServiceAccountPath": "C:\\caminho\\para\\service-account.json"
  }
}
```

## Importante sobre a Colecao

Atualmente a colecao esta fixa no repositorio como:

- `teachers`

Isso esta definido em `TeacherAPI.Infrastructure/Repositories/ProfessorRepository.cs`.

## Como Rodar o Projeto

No diretorio raiz:

```powershell
dotnet restore
dotnet build TeacherAPI.slnx
dotnet run --project TeacherAPI.API
```

Se subir com sucesso, a API ficara disponivel em URL local (ex.: `http://localhost:5091`).

## Swagger

Com a API rodando em ambiente de desenvolvimento, abra:

- `http://localhost:5091/swagger`

(ajuste a porta conforme o output do `dotnet run`)

## Endpoints Principais

- `POST /api/teachers`
- `GET /api/teachers/{id}`
- `GET /api/teachers?pageNumber=1&pageSize=10`
- `PUT /api/teachers/{id}`
- `DELETE /api/teachers/{id}`
- `GET /api/teachers/search?subject=Programming&isActive=true`

## Exemplo de Payload (POST)

```json
{
  "name": "Ana Souza",
  "subject": "Programming",
  "email": "ana@unimar.com"
}
```

## Padrao de Resposta

A API retorna o formato:

```json
{
  "success": true,
  "message": "Mensagem de retorno do endpoint",
  "data": {}
}
```
