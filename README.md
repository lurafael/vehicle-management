# Vehicle Management API (.NET 8)

API REST para cadastro de usuários, autenticação JWT e CRUD de veículos.



## Stack
- ASP.NET Core Web API (.NET 8)
- Controllers (sem Minimal APIs)
- Swagger / OpenAPI
- Entity Framework Core InMemory
- MediatR
- FluentValidation

## Estrutura da solução
- `VehicleManagement.WebApi`
- `VehicleManagement.Application`
- `VehicleManagement.Domain`
- `VehicleManagement.Infra`
- `VehicleManagement.UnitTests`
- `VehicleManagement.IntegrationTests`

## Testes Automatizados
Status atual da fase de testes:
- Projetos de teste criados e adicionados na solution.
- Suíte de UnitTests enxuta, focada em pontos sensíveis do domínio (validações críticas, autenticação e regras de negócio).
- Projeto de IntegrationTests criado e compilando (com teste placeholder inicial).


## Como executar
1. Entre na pasta da API:
```bash
cd VehicleManagement.WebApi
```

2. Restaure as dependências e execute:
```bash
dotnet restore
dotnet run
```

3. Abra o Swagger:
- `http://localhost:5048/swagger`
- `https://localhost:7078/swagger`

## Usuário seed
No startup, o seed cria um usuário admin (se ainda não existir):
- `login`: `admin`
- `senha`: `admin123`
- `nome`: `Administrador`

## Como usar o Authorize no Swagger
1. Faça login em `POST /api/auth/login` com `admin/admin123`.
2. Copie o valor de `token` retornado.
3. Clique em **Authorize** no Swagger.
4. Informe no campo:
```text
Bearer SEU_TOKEN_AQUI
```
5. Confirme em **Authorize** e depois **Close**.
6. Chame endpoints de `Veículos` normalmente.

## Endpoints e exemplos JSON

### 1) POST `/api/usuarios`
Cadastra usuário.

Request:
```json
{
  "nome": "Joao Silva",
  "login": "joao",
  "senha": "senha123"
}
```

Response `201 Created`:
```json
{
  "id": "9b840857-6e8a-4f3a-a6f0-413c9ed9d404",
  "nome": "Joao Silva",
  "login": "joao"
}
```

### 2) GET `/api/usuarios/{id}`
Busca usuário por id.

Exemplo:
```text
GET /api/usuarios/9b840857-6e8a-4f3a-a6f0-413c9ed9d404
```

Response `200 OK`:
```json
{
  "id": "9b840857-6e8a-4f3a-a6f0-413c9ed9d404",
  "nome": "Joao Silva",
  "login": "joao"
}
```

### 3) POST `/api/auth/login`
Autentica usuário e retorna JWT.

Request:
```json
{
  "login": "admin",
  "senha": "admin123"
}
```

Response `200 OK`:
```json
{
  "token": "<jwt>",
  "expiresIn": 3600
}
```

### 4) POST `/api/veiculos` (protegido)
Cadastra veículo.

Request:
```json
{
  "descricao": "Carro compacto",
  "marca": 1,
  "modelo": "Mobi",
  "valor": 65000.00
}
```

Response `201 Created`:
```json
{
  "id": "f7256e3d-6e2b-4f3e-a5ec-8ef35b996b5b",
  "descricao": "Carro compacto",
  "marca": "Fiat",
  "modelo": "Mobi",
  "valor": 65000.00
}
```

### 5) GET `/api/veiculos` (protegido)
Lista veículos (ordenado por data de criação desc).

Response `200 OK`:
```json
[
  {
    "id": "f7256e3d-6e2b-4f3e-a5ec-8ef35b996b5b",
    "descricao": "Carro compacto",
    "marca": "Fiat",
    "modelo": "Mobi",
    "valor": 65000.00
  }
]
```

### 6) GET `/api/veiculos/{id}` (protegido)
Busca veículo por id.

Exemplo:
```text
GET /api/veiculos/f7256e3d-6e2b-4f3e-a5ec-8ef35b996b5b
```

Response `200 OK`:
```json
{
  "id": "f7256e3d-6e2b-4f3e-a5ec-8ef35b996b5b",
  "descricao": "Carro compacto",
  "marca": "Fiat",
  "modelo": "Mobi",
  "valor": 65000.00
}
```

### 7) PUT `/api/veiculos/{id}` (protegido)
Atualiza veículo.

Request:
```json
{
  "descricao": "Carro compacto atualizado",
  "marca": 1,
  "modelo": "Mobi Like",
  "valor": 69000.00
}
```

Response `200 OK`:
```json
{
  "id": "f7256e3d-6e2b-4f3e-a5ec-8ef35b996b5b",
  "descricao": "Carro compacto atualizado",
  "marca": "Fiat",
  "modelo": "Mobi Like",
  "valor": 69000.00
}
```

### 8) DELETE `/api/veiculos/{id}` (protegido)
Remove veículo.

Exemplo:
```text
DELETE /api/veiculos/f7256e3d-6e2b-4f3e-a5ec-8ef35b996b5b
```

Response `204 No Content`

Execução dos testes (na raiz do repositório):
```bash
dotnet test VehicleManagement.WebApi/VehicleManagement.WebApi.sln
```

## Roadmap e Milestones
As entregas foram planejadas e executadas por fases, com rastreabilidade no GitHub.

| Fase | Escopo | Milestone |
|---|---|---|
| Fase 1 | Fundação | [Milestone 1](https://github.com/lurafael/vehicle-management/milestone/1?closed=1) |
| Fase 2 | Domain | [Milestone 2](https://github.com/lurafael/vehicle-management/milestone/2?closed=1) |
| Fase 3 | Infra | [Milestone 3](https://github.com/lurafael/vehicle-management/milestone/3?closed=1) |
| Fase 4 | Application - Base | [Milestone 4](https://github.com/lurafael/vehicle-management/milestone/4?closed=1) |
| Fase 5 | Application - CQRS Usuários | [Milestone 5](https://github.com/lurafael/vehicle-management/milestone/5?closed=1) |
| Fase 6 | Application - CQRS Auth | [Milestone 6](https://github.com/lurafael/vehicle-management/milestone/6?closed=1) |
| Fase 7 | Application - CQRS Veículos | [Milestone 7](https://github.com/lurafael/vehicle-management/milestone/7?closed=1) |
| Fase 8 | WebApi | [Milestone 8](https://github.com/lurafael/vehicle-management/milestone/8?closed=1) |
| Fase 9 | Configuração Final | [Milestone 9](https://github.com/lurafael/vehicle-management/milestone/9?closed=1) |
| Fase 10 | Documentação (README.md) | [Milestone 10](https://github.com/lurafael/vehicle-management/milestone/10?closed=1) |
| Fase 11 | Testes | [Milestone 11](https://github.com/lurafael/vehicle-management/milestone/11?closed=1) |

Para visualizar o histórico completo de entregas concluídas, acesse as Milestones **[clicando aqui](https://github.com/lurafael/vehicle-management/milestones?state=closed)**
