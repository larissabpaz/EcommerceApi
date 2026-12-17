# 🛒 E-Commerce Web API (.NET 11)

![.NET 11 Build & Test](https://github.com)

API RESTful completa para gerenciamento de um E-Commerce, construída com **.NET 11**, **C# 15** e **PostgreSQL 18**, seguindo os princípios de **Clean Architecture**, **Domain-Driven Design (DDD) pragmático** e **SOLID**.

O projeto foi desenhado para demonstrar práticas modernas de desenvolvimento backend, incluindo autenticação segura com JWT + Refresh Tokens rotativos, autenticação em dois fatores (2FA/TOTP), transações atômicas de estoque, notificações em tempo real via SignalR e testes unitários automatizados.

---

## 🏗️ Arquitetura e Estrutura do Projeto

A solução está dividida em camadas desacopladas, garantindo que as regras de negócio (`Domain` e `Application`) não dependam de frameworks externos ou detalhes de banco de dados:

```text
EcommerceApi/
├── src/
│   ├── EcommerceApi.Domain/          # Entidades ricas, Enums e Exceções de domínio (Zero dependências)
│   ├── EcommerceApi.Application/     # Casos de uso (Services), DTOs (records) e Interfaces
│   ├── EcommerceApi.Infrastructure/  # EF Core 11, PostgreSQL, Migrations, JWT, 2FA, SignalR e Seeder
│   └── EcommerceApi.Api/             # Controllers RESTful, Middlewares (ProblemDetails) e OpenAPI/Scalar
└── tests/
    └── EcommerceApi.UnitTests/       # Testes unitários isolados com xUnit, Moq e EF Core InMemory
```

### Principais Decisões Técnicas
* **Domínio Encapsulado:** Entidades como `Product`, `Order` e `User` protegem suas próprias invariantes (validação de preço, débito/estorno de estoque e transição de status), evitando modelos anêmicos.
* **Transações Atômicas:** A criação de pedidos (`OrderService`) utiliza transações explícitas no PostgreSQL. Caso qualquer item do carrinho não possua estoque suficiente, toda a operação sofre *rollback* automático.
* **Separação de Perfis (RBAC):** Controle de acesso baseado em *Roles* (`Admin` e `Customer`). Visitantes podem navegar pelo catálogo, apenas administradores gerenciam produtos e atualizam status de pedidos, e clientes acessam exclusivamente seus próprios pedidos.
* **Tratamento Global de Erros:** Implementação nativa de `IExceptionHandler` convertendo exceções de negócio e falhas inesperadas em respostas padronizadas **RFC 9457 (`ProblemDetails`)**, sem expor *stack traces*.
* **Database Seeder Idempotente:** Na inicialização da aplicação, as *migrations* pendentes são aplicadas automaticamente e o banco é populado com um usuário administrador e um catálogo inicial caso esteja vazio.

---

## 🚀 Tecnologias Utilizadas

* **Plataforma:** .NET 11 / ASP.NET Core Web API / C# 15
* **Banco de Dados & ORM:** PostgreSQL 18 + Entity Framework Core 11 (`Npgsql`)
* **Segurança:** JWT Bearer Authentication, Refresh Tokens, BCrypt (hash de senhas) e Otp.NET (2FA/TOTP)
* **Tempo Real:** ASP.NET Core SignalR
* **Documentação:** OpenAPI nativo + Scalar UI
* **Testes:** xUnit, Moq e EF Core InMemory

---

## ⚙️ Como Executar o Projeto

### Pré-requisitos
* [.NET 11 SDK](https://microsoft.com)
* [PostgreSQL 18](https://postgresql.org) rodando localmente na porta `5432`

### Passo a passo

1. **Clone o repositório:**
   ```bash
   git clone https://github.com/larissabpaz/EcommerceApi.git
   cd EcommerceApi
   ```

2. **Configure a conexão e a chave JWT:**
   No arquivo `src/EcommerceApi.Api/appsettings.Development.json`, ajuste a senha do seu PostgreSQL e defina uma chave secreta com pelo menos 32 caracteres:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=ecommerce_db;Username=postgres;Password=SUA_SENHA"
     },
     "Jwt": {
       "Key": "SuaChaveSuperSecretaComPeloMenos32Caracteres!",
       "Issuer": "EcommerceApi",
       "Audience": "EcommerceClients"
     }
   }
   ```

3. **Execute a aplicação:**
   ```bash
   dotnet run --project src/EcommerceApi.Api --launch-profile https
   ```
   *(O banco de dados `ecommerce_db`, as tabelas e os dados iniciais serão criados automaticamente na primeira execução).*

4. **Acesse a documentação interativa:**
   Abra no navegador: `https://localhost:7209/scalar`

---

## 🔑 Credenciais Padrão (Database Seeder)

Para facilitar os testes de rotas protegidas (`Admin`), utilize as credenciais criadas automaticamente pelo Seeder:

* **E-mail:** `admin@ecommerce.com`
* **Senha:** `Admin@123`

---

## 📌 Principais Endpoints

### Autenticação (`/api/Auth`)

| Método | Rota | Acesso | Descrição |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/Auth/register` | Público | Cadastra um novo usuário (`Customer` ou `Admin`) |
| `POST` | `/api/Auth/login` | Público | Autentica e retorna `AccessToken` + `RefreshToken` |
| `POST` | `/api/Auth/refresh` | Público | Renova o token expirado e revoga o anterior |
| `POST` | `/api/Auth/2fa/setup` | Autenticado | Gera segredo e URI para ativar 2FA (TOTP) |

### Produtos (`/api/Products`)

| Método | Rota | Acesso | Descrição |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/Products` | Público | Lista produtos com paginação, filtros (nome, categoria, preço) e ordenação |
| `GET` | `/api/Products/{id}` | Público | Retorna os detalhes de um produto específico |
| `POST` | `/api/Products` | `Admin` | Cadastra um novo produto no catálogo |
| `PUT` | `/api/Products/{id}` | `Admin` | Atualiza dados e estoque de um produto |
| `DELETE` | `/api/Products/{id}` | `Admin` | Remove um produto do catálogo |

### Pedidos e Tempo Real (`/api/Orders` & SignalR)

| Método | Rota | Acesso | Descrição |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/Orders` | Autenticado | Cria um pedido, valida e debita estoque em transação |
| `GET` | `/api/Orders/my-orders` | Autenticado | Lista o histórico de pedidos do usuário logado |
| `PATCH` | `/api/Orders/{id}/status` | `Admin` | Atualiza o status do pedido e notifica o cliente via SignalR |
| `WS` | `/hubs/orders` | Autenticado | Hub SignalR que emite o evento `OrderStatusUpdated` |

---

## 🧪 Executando os Testes Unitários

Para rodar toda a suíte de testes automatizados:

```bash
dotnet test
```
